using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;
using Shopping.Web.Models;
using Shopping.Web.Services;

namespace Shopping.Web.Pages.Account;

public class RegisterModel(IIdentityApiService identityApiService) : PageModel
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
            await identityApiService.RegisterAsync(new RegisterRequest(Input.Email, Input.Password, Input.FirstName, Input.LastName));
        }
        catch (ApiException ex)
        {
            ErrorMessage = await ex.GetUserMessageAsync();
            return Page();
        }

        TempData["StatusMessage"] = "Account created. You can now log in.";
        return RedirectToPage("/Account/Login");
    }

    public class InputModel
    {
        [Required, Display(Name = "First name")]
        public string FirstName { get; set; } = default!;

        [Required, Display(Name = "Last name")]
        public string LastName { get; set; } = default!;

        [Required, EmailAddress, Display(Name = "Email")]
        public string Email { get; set; } = default!;

        [Required, DataType(DataType.Password), Display(Name = "Password")]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = default!;

        [Required, DataType(DataType.Password), Display(Name = "Confirm password")]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = default!;
    }
}
