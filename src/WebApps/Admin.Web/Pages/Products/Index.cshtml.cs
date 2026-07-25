using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.Products;

public class IndexModel(ICatalogApiService catalogApiService) : PageModel
{
    private const int PageSize = 20;

    public List<ProductModel> Products { get; set; } = [];
    public int PageIndex { get; set; }
    public int TotalPages { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync(int pageIndex = 0)
    {
        var result = await catalogApiService.GetProductsAsync(pageIndex, PageSize);
        Products = result.Data;
        PageIndex = result.PageIndex;
        TotalPages = Math.Max(1, (int)Math.Ceiling(result.Count / (double)PageSize));
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        try
        {
            await catalogApiService.DeleteProductAsync(id);
            return new JsonResult(new { success = true });
        }
        catch (ApiException ex)
        {
            return new JsonResult(new { success = false, message = await ex.GetUserMessageAsync() }) { StatusCode = 400 };
        }
    }
}
