using Carter;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Search.API.Models;

namespace Search.API.Endpoints;

public class SearchProductsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/search/products", async (string? q, string? category, string? brand, decimal? minPrice, decimal? maxPrice, ElasticsearchClient client) =>
        {
            var filters = new List<Action<QueryDescriptor<ProductDocument>>>();

            // Dynamic ES mapping indexes plain string fields as "text" (analyzed) plus an
            // automatic ".keyword" sub-field (exact, not analyzed) — Term filters need the
            // latter, or "Smart Phone" would only match after tokenizing/lowercasing.
            if (!string.IsNullOrWhiteSpace(category))
            {
                filters.Add(f => f.Term(t => t.Field("category.keyword").Value(category!)));
            }

            if (!string.IsNullOrWhiteSpace(brand))
            {
                filters.Add(f => f.Term(t => t.Field("brand.keyword").Value(brand!)));
            }

            if (minPrice.HasValue || maxPrice.HasValue)
            {
                filters.Add(f => f.Range(r => r.NumberRange(nr =>
                {
                    nr.Field("price");
                    if (minPrice.HasValue) nr.Gte((double)minPrice.Value);
                    if (maxPrice.HasValue) nr.Lte((double)maxPrice.Value);
                })));
            }

            var response = await client.SearchAsync<ProductDocument>(s => s
                .Indices("products")
                .Size(50)
                .Query(query => query.Bool(b =>
                {
                    if (string.IsNullOrWhiteSpace(q))
                    {
                        b.Must(m => m.MatchAll(_ => { }));
                    }
                    else
                    {
                        b.Must(m => m.MultiMatch(mm => mm
                            .Fields(new[] { "name", "description", "category", "brand" })
                            .Query(q)
                            .Fuzziness(new Fuzziness("AUTO"))));
                    }

                    if (filters.Count > 0)
                    {
                        b.Filter(filters.ToArray());
                    }
                })));

            return Results.Ok(response.Documents);
        })
        .WithName("SearchProducts")
        .Produces<IReadOnlyCollection<ProductDocument>>(StatusCodes.Status200OK)
        .WithTags("Search");
    }
}
