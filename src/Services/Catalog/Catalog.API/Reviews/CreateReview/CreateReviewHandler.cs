using BuildingBlocks.CQRS;
using BuildingBlocks.Exceptions;
using Catalog.API.Exceptions;
using Catalog.API.Models;
using FluentValidation;
using Marten;

namespace Catalog.API.Reviews.CreateReview;

public record CreateReviewCommand(Guid ProductId, Guid CustomerId, string CustomerName, int Rating, string? Comment)
    : ICommand<CreateReviewResult>;

public record CreateReviewResult(Guid Id, double RatingAverage, int RatingCount);

public class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Comment).MaximumLength(1000);
    }
}

public class CreateReviewCommandHandler(IDocumentSession session)
    : ICommandHandler<CreateReviewCommand, CreateReviewResult>
{
    public async Task<CreateReviewResult> Handle(CreateReviewCommand command, CancellationToken cancellationToken)
    {
        var product = await session.LoadAsync<Product>(command.ProductId, cancellationToken)
            ?? throw new ProductNotFoundException(command.ProductId);

        var alreadyReviewed = await session.Query<Review>()
            .AnyAsync(r => r.ProductId == command.ProductId && r.CustomerId == command.CustomerId, cancellationToken);

        if (alreadyReviewed)
        {
            throw new BadRequestException("You have already reviewed this product.");
        }

        var review = new Review
        {
            Id = Guid.NewGuid(),
            ProductId = command.ProductId,
            CustomerId = command.CustomerId,
            CustomerName = command.CustomerName,
            Rating = command.Rating,
            Comment = command.Comment
        };

        session.Store(review);

        // Marten has no cross-document triggers, so the average is recomputed here and stored
        // on the Product in the same SaveChangesAsync batch as the new Review — no background job.
        var ratings = (await session.Query<Review>()
            .Where(r => r.ProductId == command.ProductId)
            .Select(r => r.Rating)
            .ToListAsync(cancellationToken)).ToList();
        ratings.Add(command.Rating);

        product.RatingCount = ratings.Count;
        product.RatingAverage = ratings.Average();
        session.Update(product);

        await session.SaveChangesAsync(cancellationToken);

        return new CreateReviewResult(review.Id, product.RatingAverage, product.RatingCount);
    }
}
