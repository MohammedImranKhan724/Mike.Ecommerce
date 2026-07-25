using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Basket.API.Wishlists.RemoveFromWishlist;

public class RemoveFromWishlistEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/wishlist/items/{productId:guid}", async (Guid productId, ClaimsPrincipal user, ISender sender) =>
        {
            var userName = user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await sender.Send(new RemoveFromWishlistCommand(userName, productId));
            return Results.Ok(result);
        })
        .RequireAuthorization()
        .WithName("RemoveFromWishlist")
        .Produces<RemoveFromWishlistResult>(StatusCodes.Status200OK)
        .WithTags("Wishlist");
    }
}
