using System.ComponentModel.DataAnnotations;
using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.Products;

public class CreateModel(ICatalogApiService catalogApiService) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<CategoryModel> AvailableCategories { get; set; } = [];

    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        AvailableCategories = await catalogApiService.GetCategoriesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        AvailableCategories = await catalogApiService.GetCategoriesAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var imageUrls = ParseLines(Input.ImageUrlsText);
        var selectedCategories = AvailableCategories.Where(c => Input.CategoryIds.Contains(c.Id)).ToList();

        if (selectedCategories.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Select at least one category.");
            return Page();
        }

        var request = new CreateProductRequest(
            Input.Name,
            selectedCategories.Select(c => c.Name).ToList(),
            Input.Description,
            imageUrls.Count > 0 ? imageUrls[0] : "placeholder.png",
            Input.Price,
            Input.Brand,
            imageUrls,
            Input.CategoryIds);

        try
        {
            await catalogApiService.CreateProductAsync(request);
        }
        catch (ApiException ex)
        {
            ErrorMessage = await ex.GetUserMessageAsync();
            return Page();
        }

        TempData["StatusMessage"] = $"Product \"{Input.Name}\" created.";
        return RedirectToPage("/Products/Index");
    }

    private static List<string> ParseLines(string? text) =>
        (text ?? string.Empty)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

    public class InputModel
    {
        [Required, StringLength(150)]
        public string Name { get; set; } = default!;

        [StringLength(100)]
        public string Brand { get; set; } = default!;

        [Required]
        public string Description { get; set; } = default!;

        [Required, Range(0.01, 50_000_000)]
        public decimal Price { get; set; }

        [Display(Name = "Image URLs (one per line)")]
        public string? ImageUrlsText { get; set; }

        public List<Guid> CategoryIds { get; set; } = [];
    }
}
