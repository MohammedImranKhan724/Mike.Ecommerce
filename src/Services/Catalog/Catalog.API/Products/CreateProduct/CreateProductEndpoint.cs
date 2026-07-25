using BuildingBlocks.Auth.Constants;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Catalog.API.Products.CreateProduct;

public record CreateProductRequest(
    string Name,
    List<string> Category,
    string Description,
    string ImageFile,
    decimal Price,
    string? Brand = null,
    List<string>? ImageUrls = null,
    List<Guid>? CategoryIds = null);

public record CreateProductResponse(Guid Id);

public class CreateProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/products", async (CreateProductRequest request, ISender sender) =>
        {
            var command = new CreateProductCommand(
                request.Name,
                request.Category,
                request.Description,
                request.ImageFile,
                request.Price,
                request.Brand ?? string.Empty,
                request.ImageUrls ?? [],
                request.CategoryIds ?? []);
            var result = await sender.Send(command);
            return Results.Created($"/products/{result.Id}", new CreateProductResponse(result.Id));
        })
        .RequireAuthorization(Permissions.CatalogWrite)
        .WithName("CreateProduct")
        .Produces<CreateProductResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithTags("Products");
    }
}
