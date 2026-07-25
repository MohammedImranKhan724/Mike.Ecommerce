using BuildingBlocks.CQRS;
using BuildingBlocks.Pagination;
using Catalog.API.Models;
using Marten;
using Marten.Pagination;

namespace Catalog.API.Reviews.GetReviewsByProduct;

public record GetReviewsByProductQuery(Guid ProductId, int PageIndex = 0, int PageSize = 10) : IQuery<GetReviewsByProductResult>;

public record GetReviewsByProductResult(PaginatedResult<Review> Reviews);

public class GetReviewsByProductQueryHandler(IDocumentSession session)
    : IQueryHandler<GetReviewsByProductQuery, GetReviewsByProductResult>
{
    public async Task<GetReviewsByProductResult> Handle(GetReviewsByProductQuery query, CancellationToken cancellationToken)
    {
        var reviews = await session.Query<Review>()
            .Where(r => r.ProductId == query.ProductId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToPagedListAsync(query.PageIndex + 1, query.PageSize, cancellationToken);

        return new GetReviewsByProductResult(new PaginatedResult<Review>(query.PageIndex, query.PageSize, reviews.TotalItemCount, reviews));
    }
}
