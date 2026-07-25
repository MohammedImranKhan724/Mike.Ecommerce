using BuildingBlocks.CQRS;
using Catalog.API.Models;
using Marten;

namespace Catalog.API.Categories.GetCategories;

public record GetCategoriesQuery : IQuery<GetCategoriesResult>;

public record GetCategoriesResult(IReadOnlyList<Category> Categories);

public class GetCategoriesQueryHandler(IDocumentSession session)
    : IQueryHandler<GetCategoriesQuery, GetCategoriesResult>
{
    public async Task<GetCategoriesResult> Handle(GetCategoriesQuery query, CancellationToken cancellationToken)
    {
        var categories = await session.Query<Category>()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return new GetCategoriesResult(categories);
    }
}
