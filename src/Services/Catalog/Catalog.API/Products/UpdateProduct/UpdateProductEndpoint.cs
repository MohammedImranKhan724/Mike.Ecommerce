using BuildingBlocks.Auth.Constants;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Catalog.API.Products.UpdateProduct;

public record UpdateProductRequest(
    string Name,
    List<string> Category,
    string Description,
    string ImageFile,
    decimal Price,
    string? Brand = null,
    List<string>? ImageUrls = null,
    List<Guid>? CategoryIds = null);

public class UpdateProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/products/{id:guid}", async (Guid id, UpdateProductRequest request, ISender sender) =>
        {
            var command = new UpdateProductCommand(
                id,
                request.Name,
                request.Category,
                request.Description,
                request.ImageFile,
                request.Price,
                request.Brand ?? string.Empty,
                request.ImageUrls ?? [],
                request.CategoryIds ?? []);
            var result = await sender.Send(command);
            return Results.Ok(result);
        })
        .RequireAuthorization(Permissions.CatalogWrite)
        .WithName("UpdateProduct")
        .Produces<UpdateProductResult>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithTags("Products");
    }
}
