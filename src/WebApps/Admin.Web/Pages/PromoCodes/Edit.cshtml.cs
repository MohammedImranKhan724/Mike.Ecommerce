using System.ComponentModel.DataAnnotations;
using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.PromoCodes;

public class EditModel(IDiscountApiService discountApiService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int Id { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var promoCodes = await discountApiService.GetPromoCodesAsync();
        var promo = promoCodes.FirstOrDefault(p => p.Id == Id);

        if (promo is null)
        {
            return NotFound();
        }

        Input = new InputModel
        {
            Code = promo.Code,
            Type = promo.Type,
            Value = promo.Value,
            MinOrderAmount = promo.MinOrderAmount,
            ExpiresAtUtc = promo.ExpiresAtUtc,
            MaxUses = promo.MaxUses,
            IsActive = promo.IsActive
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await discountApiService.UpdatePromoCodeAsync(Id, new UpdatePromoCodeRequest(
                Input.Code, Input.Type, Input.Value, Input.MinOrderAmount, Input.ExpiresAtUtc, Input.MaxUses, Input.IsActive));
        }
        catch (ApiException ex)
        {
            ErrorMessage = await ex.GetUserMessageAsync();
            return Page();
        }

        TempData["StatusMessage"] = $"Promo code \"{Input.Code}\" updated.";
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
        public DateTime ExpiresAtUtc { get; set; }

        [Required, Range(1, 1_000_000)]
        public int MaxUses { get; set; }

        public bool IsActive { get; set; }
    }
}
