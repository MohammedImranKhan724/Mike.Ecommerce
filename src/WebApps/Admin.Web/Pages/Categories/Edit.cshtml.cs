using System.ComponentModel.DataAnnotations;
using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.Categories;

public class EditModel(ICatalogApiService catalogApiService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var categories = await catalogApiService.GetCategoriesAsync();
        var category = categories.FirstOrDefault(c => c.Id == Id);

        if (category is null)
        {
            return NotFound();
        }

        Input = new InputModel { Name = category.Name, Slug = category.Slug, Description = category.Description };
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
            await catalogApiService.UpdateCategoryAsync(Id, new UpdateCategoryRequest(Input.Name, Input.Slug, Input.Description));
        }
        catch (ApiException ex)
        {
            ErrorMessage = await ex.GetUserMessageAsync();
            return Page();
        }

        TempData["StatusMessage"] = $"Category \"{Input.Name}\" updated.";
        return RedirectToPage("/Categories/Index");
    }

    public class InputModel
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = default!;

        [Required, StringLength(100)]
        public string Slug { get; set; } = default!;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
