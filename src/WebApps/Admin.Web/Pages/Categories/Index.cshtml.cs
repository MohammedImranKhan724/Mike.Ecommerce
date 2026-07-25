using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.Categories;

public class IndexModel(ICatalogApiService catalogApiService) : PageModel
{
    public List<CategoryModel> Categories { get; set; } = [];

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        Categories = await catalogApiService.GetCategoriesAsync();
        Categories = [.. Categories.OrderBy(c => c.Name)];
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        try
        {
            await catalogApiService.DeleteCategoryAsync(id);
            return new JsonResult(new { success = true });
        }
        catch (ApiException ex)
        {
            return new JsonResult(new { success = false, message = await ex.GetUserMessageAsync() }) { StatusCode = 400 };
        }
    }
}
