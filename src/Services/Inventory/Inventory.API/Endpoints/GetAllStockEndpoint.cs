using BuildingBlocks.Pagination;
using Carter;
using Inventory.API.Data;
using Inventory.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Endpoints;

public class GetAllStockEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/inventory", async ([AsParameters] PaginationRequest request, InventoryDbContext dbContext) =>
        {
            var totalCount = await dbContext.ProductStocks.LongCountAsync();

            var stocks = await dbContext.ProductStocks
                .OrderBy(s => s.ProductId)
                .Skip(request.PageIndex * request.PageSize)
                .Take(request.PageSize)
                .AsNoTracking()
                .ToListAsync();

            return Results.Ok(new PaginatedResult<ProductStock>(request.PageIndex, request.PageSize, totalCount, stocks));
        })
        .WithName("GetAllStock")
        .WithTags("Inventory");
    }
}
