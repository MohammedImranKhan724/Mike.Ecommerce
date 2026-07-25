using BuildingBlocks.Auth.Constants;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Ordering.Application.Orders.Commands.UpdateOrderStatus;
using Ordering.Domain.Enums;

namespace Ordering.API.Endpoints;

public record UpdateOrderStatusRequest(OrderStatus Status);

public class UpdateOrderStatusEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/orders/{id:guid}/status", async (Guid id, UpdateOrderStatusRequest request, ISender sender) =>
        {
            var result = await sender.Send(new UpdateOrderStatusCommand(id, request.Status));
            return Results.Ok(result);
        })
        .RequireAuthorization(Permissions.OrdersWrite)
        .WithName("UpdateOrderStatus")
        .Produces<UpdateOrderStatusResult>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithTags("Orders");
    }
}
