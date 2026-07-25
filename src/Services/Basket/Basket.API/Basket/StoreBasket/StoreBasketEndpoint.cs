using Basket.API.Models;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Basket.API.Basket.StoreBasket;

public record StoreBasketRequest(List<ShoppingCartItem> Items);

public class StoreBasketEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/basket", async (StoreBasketRequest request, ClaimsPrincipal user, ISender sender) =>
        {
            var userName = user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var cart = new ShoppingCart(userName) { Items = request.Items };

            var result = await sender.Send(new StoreBasketCommand(cart));
            return Results.Ok(result);
        })
        .RequireAuthorization()
        .WithName("StoreBasket")
        .Produces<StoreBasketResult>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithTags("Basket");
    }
}
