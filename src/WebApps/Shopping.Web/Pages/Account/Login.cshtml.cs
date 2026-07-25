using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;
using Shopping.Web.Models;
using Shopping.Web.Services;

namespace Shopping.Web.Pages.Account;

public class LoginModel(IIdentityApiService identityApiService) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;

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

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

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
