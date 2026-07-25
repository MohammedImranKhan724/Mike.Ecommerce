using BuildingBlocks.Auth.Constants;
using BuildingBlocks.Pagination;
using Carter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Payment.API.Data;
using Payment.API.Models;

namespace Payment.API.Endpoints;

public class GetPaymentsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/payments", async ([AsParameters] PaginationRequest request, PaymentDbContext dbContext) =>
        {
            var totalCount = await dbContext.PaymentTransactions.LongCountAsync();

            var transactions = await dbContext.PaymentTransactions
                .OrderByDescending(t => t.CreatedAtUtc)
                .Skip(request.PageIndex * request.PageSize)
                .Take(request.PageSize)
                .AsNoTracking()
                .ToListAsync();

            return Results.Ok(new PaginatedResult<PaymentTransaction>(request.PageIndex, request.PageSize, totalCount, transactions));
        })
        .RequireAuthorization(Permissions.PaymentProcess)
        .WithName("GetPayments")
        .WithTags("Payments");
    }
}
