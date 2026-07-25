using Basket.API.Models;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Basket.API.Wishlists.AddToWishlist;

public record AddToWishlistRequest(Guid ProductId, string ProductName, decimal Price);

public class AddToWishlistEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/wishlist/items", async (AddToWishlistRequest request, ClaimsPrincipal user, ISender sender) =>
        {
            var userName = user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new AddToWishlistCommand(userName, request.ProductId, request.ProductName, request.Price);
            var result = await sender.Send(command);
            return Results.Ok(result.Wishlist);
        })
        .RequireAuthorization()
        .WithName("AddToWishlist")
        .Produces<Wishlist>(StatusCodes.Status200OK)
        .WithTags("Wishlist");
    }
}
