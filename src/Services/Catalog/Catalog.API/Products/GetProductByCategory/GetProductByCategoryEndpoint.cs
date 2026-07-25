using Carter;
using Catalog.API.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Catalog.API.Products.GetProductByCategory;

public class GetProductByCategoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products/category/{category}", async (string category, ISender sender) =>
        {
            var result = await sender.Send(new GetProductByCategoryQuery(category));
            return Results.Ok(result.Products);
        })
        .WithName("GetProductByCategory")
        .Produces<IReadOnlyList<Product>>(StatusCodes.Status200OK)
        .WithTags("Products");
    }
}
