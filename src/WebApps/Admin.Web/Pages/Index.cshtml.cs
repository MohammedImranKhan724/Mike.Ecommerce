using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Web.Pages;

public class IndexModel(ICatalogApiService catalogApiService, IOrderingApiService orderingApiService, IInventoryApiService inventoryApiService) : PageModel
{
    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
    public int OrderCount { get; set; }
    public int LowStockCount { get; set; }

    public async Task OnGetAsync()
    {
        var products = await catalogApiService.GetProductsAsync(0, 1);
        ProductCount = (int)products.Count;

        var categories = await catalogApiService.GetCategoriesAsync();
        CategoryCount = categories.Count;

        var orders = await orderingApiService.GetOrdersAsync(0, 1);
        OrderCount = (int)orders.Count;

        var stock = await inventoryApiService.GetAllStockAsync(0, 200);
        LowStockCount = stock.Data.Count(s => s.QuantityAvailable <= 5);
    }
}
