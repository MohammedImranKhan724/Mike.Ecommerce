using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shopping.Web.Models;
using Shopping.Web.Services;

namespace Shopping.Web.Pages.Account;

public class LogoutModel(IIdentityApiService identityApiService) : PageModel
{
    public async Task<IActionResult> OnGetAsync()
    {
        var refreshToken = await HttpContext.GetTokenAsync("refresh_token");

        if (!string.IsNullOrEmpty(refreshToken))
        {
            try
            {
                await identityApiService.RevokeAsync(new RefreshTokenRequest(refreshToken));
            }
            catch
            {
                // Best-effort — the cookie is cleared regardless, so the user is signed out
                // locally even if the backend session revocation call fails.
            }
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToPage("/Index");
    }
}
