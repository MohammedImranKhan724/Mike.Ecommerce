using Microsoft.AspNetCore.Mvc.RazorPages;
using Shopping.Web.Models;
using Shopping.Web.Services;

namespace Shopping.Web.Pages;

public class IndexModel(ICatalogApiService catalogApiService) : PageModel
{
    public List<ProductModel> FeaturedProducts { get; set; } = [];

    public async Task OnGetAsync()
    {
        var result = await catalogApiService.GetProductsAsync(0, 4);
        FeaturedProducts = result.Data;
    }
}
