using Carter;
using Catalog.API.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Catalog.API.Categories.GetCategories;

public class GetCategoriesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/categories", async (ISender sender) =>
        {
            var result = await sender.Send(new GetCategoriesQuery());
            return Results.Ok(result.Categories);
        })
        .WithName("GetCategories")
        .Produces<IReadOnlyList<Category>>(StatusCodes.Status200OK)
        .WithTags("Categories");
    }
}
