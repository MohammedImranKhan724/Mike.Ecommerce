using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;

namespace Admin.Web.Pages.Account;

public class LoginModel(IIdentityApiService identityApiService) : PageModel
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

        AuthResponse response;
        try
        {
            response = await identityApiService.LoginAsync(new LoginRequest(Input.Email, Input.Password));
        }
        catch (ApiException ex)
        {
            ErrorMessage = await ex.GetUserMessageAsync();
            return Page();
        }

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.AccessToken);
        var roles = jwt.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();

        if (!roles.Contains("Admin"))
        {
            ErrorMessage = "This account does not have access to the admin panel.";
            return Page();
        }

        var userId = jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Email, Input.Email)
        };
        claims.AddRange(jwt.Claims.Where(c => c.Type is ClaimTypes.GivenName or ClaimTypes.Surname or ClaimTypes.Role));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var authProperties = new AuthenticationProperties { IsPersistent = true };
        authProperties.StoreTokens(
        [
            new AuthenticationToken { Name = "access_token", Value = response.AccessToken },
            new AuthenticationToken { Name = "refresh_token", Value = response.RefreshToken },
            new AuthenticationToken { Name = "expires_at", Value = response.AccessTokenExpiresAtUtc.ToString("o") }
        ]);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), authProperties);

        return RedirectToPage("/Index");
    }

    public class InputModel
    {
        [Required, EmailAddress, Display(Name = "Email")]
        public string Email { get; set; } = default!;

        [Required, DataType(DataType.Password), Display(Name = "Password")]
        public string Password { get; set; } = default!;
    }
}
