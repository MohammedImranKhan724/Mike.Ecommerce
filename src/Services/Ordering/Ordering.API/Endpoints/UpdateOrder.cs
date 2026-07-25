using BuildingBlocks.Auth.Constants;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Ordering.Application.Dtos;
using Ordering.Application.Orders.Commands.UpdateOrder;

namespace Ordering.API.Endpoints;

public class UpdateOrderEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/orders/{id:guid}", async (Guid id, OrderDto request, ISender sender) =>
        {
            var order = request with { Id = id };
            var result = await sender.Send(new UpdateOrderCommand(order));
            return Results.Ok(result);
        })
        .RequireAuthorization(Permissions.OrdersWrite)
        .WithName("UpdateOrder")
        .Produces<UpdateOrderResult>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithTags("Orders");
    }
}
