using BuildingBlocks.Auth.Constants;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Catalog.API.Categories.DeleteCategory;

public class DeleteCategoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/categories/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new DeleteCategoryCommand(id));
            return Results.Ok(result);
        })
        .RequireAuthorization(Permissions.CatalogCategoryManage)
        .WithName("DeleteCategory")
        .Produces<DeleteCategoryResult>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithTags("Categories");
    }
}
