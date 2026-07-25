using BuildingBlocks.CQRS;
using BuildingBlocks.Messaging.Events;
using Catalog.API.Models;
using FluentValidation;
using MassTransit;
using Marten;

namespace Catalog.API.Products.CreateProduct;

public record CreateProductCommand(
    string Name,
    List<string> Category,
    string Description,
    string ImageFile,
    decimal Price,
    string Brand,
    List<string> ImageUrls,
    List<Guid> CategoryIds) : ICommand<CreateProductResult>;

public record CreateProductResult(Guid Id);

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Category).NotEmpty();
        RuleFor(x => x.ImageFile).NotEmpty();
        RuleFor(x => x.Price).GreaterThan(0).LessThanOrEqualTo(50_000_000m); // ₹5 crore cap
    }
}

public class CreateProductCommandHandler(IDocumentSession session, IPublishEndpoint publishEndpoint)
    : ICommandHandler<CreateProductCommand, CreateProductResult>
{
    // Published via plain IPublishEndpoint, not the EF outbox — Catalog is Marten-backed, and
    // Search's re-index is an idempotent upsert, so eventual consistency here is an accepted
    // trade-off rather than needing transactional-outbox atomicity (see BuildingBlocks.Messaging
    // outbox wiring notes for the services where that atomicity actually matters).
    public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        // CategoryIds is the authoritative source going forward; Category (string list) is kept in
        // sync so GetProductByCategory, Search's index, and the integration events below all keep
        // working unchanged for consumers that don't know about CategoryIds yet.
        var category = command.Category;
        if (command.CategoryIds.Count > 0)
        {
            var categories = await session.LoadManyAsync<Category>(cancellationToken, command.CategoryIds);
            category = categories.Select(c => c.Name).ToList();
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Category = category,
            Description = command.Description,
            ImageFile = command.ImageFile,
            Price = command.Price,
            Brand = command.Brand,
            ImageUrls = command.ImageUrls,
            CategoryIds = command.CategoryIds
        };

        session.Store(product);
        await session.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(new ProductCreatedEvent
        {
            ProductId = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Category = product.Category,
            ImageFile = product.ImageFile,
            Brand = product.Brand,
            ImageUrls = product.ImageUrls
        }, cancellationToken);

        return new CreateProductResult(product.Id);
    }
}
