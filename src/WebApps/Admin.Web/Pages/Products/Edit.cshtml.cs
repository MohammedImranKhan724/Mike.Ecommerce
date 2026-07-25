using System.ComponentModel.DataAnnotations;
using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.Products;

public class EditModel(ICatalogApiService catalogApiService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<CategoryModel> AvailableCategories { get; set; } = [];

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        AvailableCategories = await catalogApiService.GetCategoriesAsync();

        ProductModel product;
        try
        {
            product = await catalogApiService.GetProductByIdAsync(Id);
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }

        Input = new InputModel
        {
            Name = product.Name,
            Brand = product.Brand,
            Description = product.Description,
            Price = product.Price,
            ImageUrlsText = string.Join('\n', product.ImageUrls),
            CategoryIds = product.CategoryIds
        };

        return Page();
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

        var request = new UpdateProductRequest(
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
            await catalogApiService.UpdateProductAsync(Id, request);
        }
        catch (ApiException ex)
        {
            ErrorMessage = await ex.GetUserMessageAsync();
            return Page();
        }

        TempData["StatusMessage"] = $"Product \"{Input.Name}\" updated.";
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
