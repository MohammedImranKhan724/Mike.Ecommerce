using Admin.Web.Models;
using Admin.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin.Web.Pages.Account;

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
                // Best-effort — the cookie is cleared regardless.
            }
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToPage("/Account/Login");
    }
}
