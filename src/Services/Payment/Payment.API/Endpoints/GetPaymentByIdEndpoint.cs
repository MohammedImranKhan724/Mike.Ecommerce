using Carter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Payment.API.Data;

namespace Payment.API.Endpoints;

public class GetPaymentByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/payments/{id:guid}", async (Guid id, PaymentDbContext dbContext) =>
        {
            var transaction = await dbContext.PaymentTransactions.FindAsync(id);
            return transaction is null ? Results.NotFound() : Results.Ok(transaction);
        })
        .RequireAuthorization()
        .WithName("GetPaymentById")
        .WithTags("Payments");
    }
}
