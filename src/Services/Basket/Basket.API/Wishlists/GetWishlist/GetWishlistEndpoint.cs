using Basket.API.Models;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Basket.API.Wishlists.GetWishlist;

public class GetWishlistEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/wishlist", async (ClaimsPrincipal user, ISender sender) =>
        {
            var userName = user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await sender.Send(new GetWishlistQuery(userName));
            return Results.Ok(result.Wishlist);
        })
        .RequireAuthorization()
        .WithName("GetWishlist")
        .Produces<Wishlist>(StatusCodes.Status200OK)
        .WithTags("Wishlist");
    }
}
