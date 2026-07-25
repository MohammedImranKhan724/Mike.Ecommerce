using Carter;
using Inventory.API.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Inventory.API.Endpoints;

public class GetStockByProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/inventory/{productId:guid}", async (Guid productId, InventoryDbContext dbContext) =>
        {
            var stock = await dbContext.ProductStocks.FindAsync(productId);
            return stock is null ? Results.NotFound() : Results.Ok(stock);
        })
        .WithName("GetStockByProduct")
        .WithTags("Inventory");
    }
}
