using Carter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Payment.API.Data;

namespace Payment.API.Endpoints;

public class GetPaymentsByOrderEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/payments/order/{orderId:guid}", async (Guid orderId, PaymentDbContext dbContext) =>
        {
            var transactions = await dbContext.PaymentTransactions
                .Where(t => t.OrderId == orderId)
                .OrderByDescending(t => t.CreatedAtUtc)
                .AsNoTracking()
                .ToListAsync();

            return Results.Ok(transactions);
        })
        .RequireAuthorization()
        .WithName("GetPaymentsByOrder")
        .WithTags("Payments");
    }
}
