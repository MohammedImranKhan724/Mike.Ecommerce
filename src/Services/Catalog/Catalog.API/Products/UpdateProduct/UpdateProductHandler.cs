using BuildingBlocks.CQRS;
using BuildingBlocks.Messaging.Events;
using Catalog.API.Exceptions;
using Catalog.API.Models;
using FluentValidation;
using MassTransit;
using Marten;

namespace Catalog.API.Products.UpdateProduct;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    List<string> Category,
    string Description,
    string ImageFile,
    decimal Price,
    string Brand,
    List<string> ImageUrls,
    List<Guid> CategoryIds) : ICommand<UpdateProductResult>;

public record UpdateProductResult(bool IsSuccess);

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Category).NotEmpty();
        RuleFor(x => x.ImageFile).NotEmpty();
        RuleFor(x => x.Price).GreaterThan(0).LessThanOrEqualTo(50_000_000m); // ₹5 crore cap
    }
}

public class UpdateProductCommandHandler(IDocumentSession session, IPublishEndpoint publishEndpoint)
    : ICommandHandler<UpdateProductCommand, UpdateProductResult>
{
    public async Task<UpdateProductResult> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await session.LoadAsync<Product>(command.Id, cancellationToken)
            ?? throw new ProductNotFoundException(command.Id);

        var category = command.Category;
        if (command.CategoryIds.Count > 0)
        {
            var categories = await session.LoadManyAsync<Category>(cancellationToken, command.CategoryIds);
            category = categories.Select(c => c.Name).ToList();
        }

        product.Name = command.Name;
        product.Category = category;
        product.Description = command.Description;
        product.ImageFile = command.ImageFile;
        product.Price = command.Price;
        product.Brand = command.Brand;
        product.ImageUrls = command.ImageUrls;
        product.CategoryIds = command.CategoryIds;

        session.Update(product);
        await session.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(new ProductUpdatedEvent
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

        return new UpdateProductResult(true);
    }
}
