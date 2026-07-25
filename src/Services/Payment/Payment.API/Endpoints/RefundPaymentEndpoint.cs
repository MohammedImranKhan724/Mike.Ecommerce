using BuildingBlocks.Auth.Constants;
using BuildingBlocks.Messaging.Commands;
using Carter;
using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Payment.API.Endpoints;

public record RefundPaymentRequest(decimal Amount);

public class RefundPaymentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        // Manual, admin-triggered refund (e.g. customer service issuing a refund on a completed
        // order) — goes through the same RefundPaymentCommandConsumer the saga's compensation
        // path uses, so there's exactly one place that knows how to record a refund.
        app.MapPost("/payments/order/{orderId:guid}/refund", async (Guid orderId, RefundPaymentRequest request, IPublishEndpoint publishEndpoint) =>
        {
            await publishEndpoint.Publish(new RefundPaymentCommand(orderId, request.Amount));
            return Results.Accepted();
        })
        .RequireAuthorization(Permissions.PaymentProcess)
        .WithName("RefundPayment")
        .Produces(StatusCodes.Status202Accepted)
        .WithTags("Payments");
    }
}
