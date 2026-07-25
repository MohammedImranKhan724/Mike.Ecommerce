using BuildingBlocks.Auth.Constants;
using BuildingBlocks.Messaging.Commands;
using Carter;
using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Payment.API.Endpoints;

public record ProcessPaymentRequest(Guid OrderId, Guid CustomerId, decimal Amount);

public class ProcessPaymentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        // Manual entry point for triggering a payment attempt outside the normal
        // checkout -> OrderCreatedEvent -> saga flow (e.g. admin-initiated charge, or testing
        // the mock gateway directly). Goes through the same ProcessPaymentCommandConsumer the
        // saga uses, so behavior (approve/decline threshold, PaymentTransaction recording,
        // PaymentApproved/DeclinedEvent) is identical either way.
        app.MapPost("/payments/process", async (ProcessPaymentRequest request, IPublishEndpoint publishEndpoint) =>
        {
            await publishEndpoint.Publish(new ProcessPaymentCommand(request.OrderId, request.CustomerId, request.Amount));
            return Results.Accepted();
        })
        .RequireAuthorization(Permissions.PaymentProcess)
        .WithName("ProcessPayment")
        .Produces(StatusCodes.Status202Accepted)
        .WithTags("Payments");
    }
}
