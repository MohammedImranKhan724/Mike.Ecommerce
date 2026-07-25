using System.ComponentModel.DataAnnotations;
using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.Categories;

public class CreateModel(ICatalogApiService catalogApiService) : PageModel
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
            await catalogApiService.CreateCategoryAsync(new CreateCategoryRequest(Input.Name, Input.Slug, Input.Description));
        }
        catch (ApiException ex)
        {
            ErrorMessage = await ex.GetUserMessageAsync();
            return Page();
        }

        TempData["StatusMessage"] = $"Category \"{Input.Name}\" created.";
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
