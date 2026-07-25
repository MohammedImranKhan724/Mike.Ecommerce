using BuildingBlocks.CQRS;
using BuildingBlocks.Exceptions;
using Catalog.API.Exceptions;
using Catalog.API.Models;
using Marten;

namespace Catalog.API.Reviews.DeleteReview;

public record DeleteReviewCommand(Guid ProductId, Guid ReviewId, Guid CustomerId, bool IsModerator) : ICommand<DeleteReviewResult>;

public record DeleteReviewResult(bool IsSuccess);

public class DeleteReviewCommandHandler(IDocumentSession session)
    : ICommandHandler<DeleteReviewCommand, DeleteReviewResult>
{
    public async Task<DeleteReviewResult> Handle(DeleteReviewCommand command, CancellationToken cancellationToken)
    {
        var review = await session.LoadAsync<Review>(command.ReviewId, cancellationToken)
            ?? throw new ReviewNotFoundException(command.ReviewId);

        if (review.CustomerId != command.CustomerId && !command.IsModerator)
        {
            throw new ForbiddenException("You can only delete your own review.");
        }

        session.Delete<Review>(command.ReviewId);

        var product = await session.LoadAsync<Product>(command.ProductId, cancellationToken);
        if (product is not null)
        {
            var ratings = await session.Query<Review>()
                .Where(r => r.ProductId == command.ProductId && r.Id != command.ReviewId)
                .Select(r => r.Rating)
                .ToListAsync(cancellationToken);

            product.RatingCount = ratings.Count;
            product.RatingAverage = ratings.Count > 0 ? ratings.Average() : 0;
            session.Update(product);
        }

        await session.SaveChangesAsync(cancellationToken);

        return new DeleteReviewResult(true);
    }
}
