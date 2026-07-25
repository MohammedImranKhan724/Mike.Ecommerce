using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Basket.API.Basket.DeleteBasket;

public class DeleteBasketEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/basket", async (ClaimsPrincipal user, ISender sender) =>
        {
            var userName = user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await sender.Send(new DeleteBasketCommand(userName));
            return Results.Ok(result);
        })
        .RequireAuthorization()
        .WithName("DeleteBasket")
        .Produces<DeleteBasketResult>(StatusCodes.Status200OK)
        .WithTags("Basket");
    }
}
