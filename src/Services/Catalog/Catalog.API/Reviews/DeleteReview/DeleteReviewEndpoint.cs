using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Catalog.API.Reviews.DeleteReview;

public class DeleteReviewEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/products/{productId:guid}/reviews/{reviewId:guid}", async (Guid productId, Guid reviewId, ClaimsPrincipal user, ISender sender) =>
        {
            var customerId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isModerator = user.HasClaim("permission", BuildingBlocks.Auth.Constants.Permissions.CatalogWrite);

            var result = await sender.Send(new DeleteReviewCommand(productId, reviewId, customerId, isModerator));
            return Results.Ok(result);
        })
        .RequireAuthorization()
        .WithName("DeleteReview")
        .Produces<DeleteReviewResult>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithTags("Reviews");
    }
}
