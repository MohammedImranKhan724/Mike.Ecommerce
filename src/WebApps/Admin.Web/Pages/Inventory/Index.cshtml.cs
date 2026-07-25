using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.Inventory;

public class IndexModel(IInventoryApiService inventoryApiService, ICatalogApiService catalogApiService) : PageModel
{
    public List<InventoryRow> Rows { get; set; } = [];

    public async Task OnGetAsync()
    {
        var stock = await inventoryApiService.GetAllStockAsync(0, 200);
        var products = await catalogApiService.GetProductsAsync(0, 200);
        var productNames = products.Data.ToDictionary(p => p.Id, p => p.Name);

        Rows = stock.Data
            .Select(s => new InventoryRow
            {
                ProductId = s.ProductId,
                ProductName = productNames.GetValueOrDefault(s.ProductId, "(unknown product)"),
                QuantityOnHand = s.QuantityOnHand,
                QuantityReserved = s.QuantityReserved
            })
            .OrderBy(r => r.ProductName)
            .ToList();
    }

    public async Task<IActionResult> OnPostAdjustAsync(Guid productId, int delta)
    {
        try
        {
            var updated = await inventoryApiService.AdjustStockAsync(productId, new AdjustStockRequest(delta));
            return new JsonResult(new { success = true, quantityOnHand = updated.QuantityOnHand, quantityReserved = updated.QuantityReserved, quantityAvailable = updated.QuantityAvailable });
        }
        catch (ApiException ex)
        {
            return new JsonResult(new { success = false, message = await ex.GetUserMessageAsync() }) { StatusCode = 400 };
        }
    }

    public class InventoryRow
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        public int QuantityOnHand { get; set; }
        public int QuantityReserved { get; set; }
        public int QuantityAvailable => QuantityOnHand - QuantityReserved;
    }
}
