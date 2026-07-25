using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Shopping.Web.Models;

namespace Shopping.Web.Services;

/// <summary>
/// Attaches the signed-in user's access token (stored server-side via cookie auth's
/// AuthenticationProperties, never exposed to browser JS) to every outgoing gateway request.
/// The JWT never leaves the server — jQuery only ever talks to this app's own Razor Page handlers.
/// Access tokens are short-lived (Jwt:AccessTokenExpiryMinutes, 15 min by default) — without the
/// refresh handled here, every gateway call would start 401ing 15 minutes after login.
/// </summary>
public class GatewayAuthorizationHandler(IHttpContextAccessor httpContextAccessor, IIdentityApiService identityApiService) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var httpContext = httpContextAccessor.HttpContext;

        if (httpContext is not null)
        {
            var accessToken = await GetValidAccessTokenAsync(httpContext, cancellationToken);

            if (!string.IsNullOrEmpty(accessToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }
        }

        return await base.SendAsync(request, cancellationToken);
    }

    private async Task<string?> GetValidAccessTokenAsync(HttpContext httpContext, CancellationToken cancellationToken)
    {
        var accessToken = await httpContext.GetTokenAsync("access_token");

        if (string.IsNullOrEmpty(accessToken))
        {
            return null;
        }

        var expiresAtRaw = await httpContext.GetTokenAsync("expires_at");

        // Refresh a little early (30s) so a request that's mid-flight when the token expires
        // doesn't itself race the clock.
        var needsRefresh = DateTimeOffset.TryParse(expiresAtRaw, out var expiresAt)
            && expiresAt <= DateTimeOffset.UtcNow.AddSeconds(30);

        if (!needsRefresh)
        {
            return accessToken;
        }

        var refreshToken = await httpContext.GetTokenAsync("refresh_token");
        if (string.IsNullOrEmpty(refreshToken))
        {
            return accessToken;
        }

        try
        {
            var refreshed = await identityApiService.RefreshAsync(new RefreshTokenRequest(refreshToken));

            var authResult = await httpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (authResult.Succeeded && authResult.Principal is not null && authResult.Properties is not null)
            {
                authResult.Properties.UpdateTokenValue("access_token", refreshed.AccessToken);
                authResult.Properties.UpdateTokenValue("refresh_token", refreshed.RefreshToken);
                authResult.Properties.UpdateTokenValue("expires_at", refreshed.AccessTokenExpiresAtUtc.ToString("o"));

                await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, authResult.Principal, authResult.Properties);
            }

            return refreshed.AccessToken;
        }
        catch
        {
            // Refresh token expired/revoked — fall back to the (now-expired) access token and let
            // the downstream call 401; the user gets redirected to log in again.
            return accessToken;
        }
    }
}
