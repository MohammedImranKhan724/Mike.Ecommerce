using BuildingBlocks.Auth.Constants;
using Carter;
using Inventory.API.Data;
using Inventory.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Inventory.API.Endpoints;

public record AdjustStockRequest(int QuantityDelta);

public class AdjustStockEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/inventory/{productId:guid}/adjust", async (Guid productId, AdjustStockRequest request, InventoryDbContext dbContext) =>
        {
            var stock = await dbContext.ProductStocks.FindAsync(productId);

            if (stock is null)
            {
                stock = new ProductStock { ProductId = productId };
                dbContext.ProductStocks.Add(stock);
            }

            stock.QuantityOnHand += request.QuantityDelta;

            await dbContext.SaveChangesAsync();

            return Results.Ok(stock);
        })
        .RequireAuthorization(Permissions.InventoryWrite)
        .WithName("AdjustStock")
        .WithTags("Inventory");
    }
}
