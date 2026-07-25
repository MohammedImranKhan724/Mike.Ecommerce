using BuildingBlocks.Pagination;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Catalog.API.Products.GetProducts;

public class GetProductsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products", async ([AsParameters] PaginationRequest request, ISender sender) =>
        {
            var result = await sender.Send(new GetProductsQuery(request.PageIndex, request.PageSize));
            return Results.Ok(result.Products);
        })
        .WithName("GetProducts")
        .Produces<PaginatedResult<Models.Product>>(StatusCodes.Status200OK)
        .WithTags("Products");
    }
}
