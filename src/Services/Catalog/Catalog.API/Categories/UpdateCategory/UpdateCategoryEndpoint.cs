using BuildingBlocks.Auth.Constants;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Catalog.API.Categories.UpdateCategory;

public record UpdateCategoryRequest(string Name, string Slug, string? Description);

public class UpdateCategoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/categories/{id:guid}", async (Guid id, UpdateCategoryRequest request, ISender sender) =>
        {
            var command = new UpdateCategoryCommand(id, request.Name, request.Slug, request.Description);
            var result = await sender.Send(command);
            return Results.Ok(result);
        })
        .RequireAuthorization(Permissions.CatalogCategoryManage)
        .WithName("UpdateCategory")
        .Produces<UpdateCategoryResult>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithTags("Categories");
    }
}
