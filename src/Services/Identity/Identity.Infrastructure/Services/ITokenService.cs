using Identity.Infrastructure.Models;

namespace Identity.Infrastructure.Services;

public record AuthTokenResult(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc);

public interface ITokenService
{
    Task<AuthTokenResult> GenerateTokensAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    /// <summary>Validates and rotates a refresh token, returning a new token pair, or null if invalid/expired/revoked.</summary>
    Task<AuthTokenResult?> RefreshTokensAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
}
