using BuildingBlocks.CQRS;
using BuildingBlocks.Pagination;
using Catalog.API.Models;
using Marten;
using Marten.Pagination;

namespace Catalog.API.Products.GetProducts;

public record GetProductsQuery(int PageIndex = 0, int PageSize = 10) : IQuery<GetProductsResult>;

public record GetProductsResult(PaginatedResult<Product> Products);

public class GetProductsQueryHandler(IDocumentSession session)
    : IQueryHandler<GetProductsQuery, GetProductsResult>
{
    public async Task<GetProductsResult> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        var products = await session.Query<Product>()
            .ToPagedListAsync(query.PageIndex + 1, query.PageSize, cancellationToken);

        return new GetProductsResult(new PaginatedResult<Product>(query.PageIndex, query.PageSize, products.TotalItemCount, products));
    }
}
