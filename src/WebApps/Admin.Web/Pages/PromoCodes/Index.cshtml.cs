using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.PromoCodes;

public class IndexModel(IDiscountApiService discountApiService) : PageModel
{
    public List<PromoCodeModel> PromoCodes { get; set; } = [];

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        PromoCodes = (await discountApiService.GetPromoCodesAsync()).OrderBy(p => p.Code).ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            await discountApiService.DeletePromoCodeAsync(id);
            return new JsonResult(new { success = true });
        }
        catch (ApiException ex)
        {
            return new JsonResult(new { success = false, message = await ex.GetUserMessageAsync() }) { StatusCode = 400 };
        }
    }
}
