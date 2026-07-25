using BuildingBlocks.Auth.Constants;
using BuildingBlocks.Pagination;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Ordering.Application.Orders.Queries.GetOrders;

namespace Ordering.API.Endpoints;

public class GetOrdersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/orders", async ([AsParameters] PaginationRequest request, ISender sender) =>
        {
            var result = await sender.Send(new GetOrdersQuery(request));
            return Results.Ok(result.Orders);
        })
        // Lists every customer's orders — was bare .RequireAuthorization() (any logged-in
        // customer), which let any authenticated shopper enumerate the whole order book.
        .RequireAuthorization(Permissions.OrdersRead)
        .WithName("GetOrders")
        .WithTags("Orders");
    }
}
