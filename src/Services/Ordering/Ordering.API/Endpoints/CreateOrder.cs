using BuildingBlocks.Auth.Constants;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Ordering.Application.Dtos;
using Ordering.Application.Orders.Commands.CreateOrder;

namespace Ordering.API.Endpoints;

public class CreateOrderEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/orders", async (OrderDto request, ISender sender) =>
        {
            var result = await sender.Send(new CreateOrderCommand(request));
            return Results.Created($"/orders/{result.Id}", result);
        })
        .RequireAuthorization(Permissions.OrdersWrite)
        .WithName("CreateOrder")
        .Produces<CreateOrderResult>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithTags("Orders");
    }
}
