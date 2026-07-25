using System.ComponentModel.DataAnnotations;
using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.PromoCodes;

public class CreateModel(IDiscountApiService discountApiService) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await discountApiService.CreatePromoCodeAsync(new CreatePromoCodeRequest(
                Input.Code, Input.Type, Input.Value, Input.MinOrderAmount, Input.ExpiresAtUtc, Input.MaxUses, Input.IsActive));
        }
        catch (ApiException ex)
        {
            ErrorMessage = await ex.GetUserMessageAsync();
            return Page();
        }

        TempData["StatusMessage"] = $"Promo code \"{Input.Code}\" created.";
        return RedirectToPage("/PromoCodes/Index");
    }

    public class InputModel
    {
        [Required, StringLength(30)]
        public string Code { get; set; } = default!;

        [Required]
        public string Type { get; set; } = "Percent";

        [Required, Range(0.01, 10_000_000)]
        public decimal Value { get; set; }

        [Range(0, 10_000_000)]
        public decimal MinOrderAmount { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddYears(1);

        [Required, Range(1, 1_000_000)]
        public int MaxUses { get; set; } = 100;

        public bool IsActive { get; set; } = true;
    }
}
