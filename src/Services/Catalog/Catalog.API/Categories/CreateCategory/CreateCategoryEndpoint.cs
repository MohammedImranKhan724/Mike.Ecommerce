using BuildingBlocks.Auth.Constants;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Catalog.API.Categories.CreateCategory;

public record CreateCategoryRequest(string Name, string Slug, string? Description);

public record CreateCategoryResponse(Guid Id);

public class CreateCategoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/categories", async (CreateCategoryRequest request, ISender sender) =>
        {
            var command = new CreateCategoryCommand(request.Name, request.Slug, request.Description);
            var result = await sender.Send(command);
            return Results.Created($"/categories/{result.Id}", new CreateCategoryResponse(result.Id));
        })
        .RequireAuthorization(Permissions.CatalogCategoryManage)
        .WithName("CreateCategory")
        .Produces<CreateCategoryResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithTags("Categories");
    }
}
