using BuildingBlocks.Pagination;
using Carter;
using Catalog.API.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Catalog.API.Reviews.GetReviewsByProduct;

public class GetReviewsByProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products/{productId:guid}/reviews", async (Guid productId, [AsParameters] PaginationRequest request, ISender sender) =>
        {
            var result = await sender.Send(new GetReviewsByProductQuery(productId, request.PageIndex, request.PageSize));
            return Results.Ok(result.Reviews);
        })
        .WithName("GetReviewsByProduct")
        .Produces<PaginatedResult<Review>>(StatusCodes.Status200OK)
        .WithTags("Reviews");
    }
}
