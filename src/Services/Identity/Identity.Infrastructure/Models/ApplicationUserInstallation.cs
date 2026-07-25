using Identity.Infrastructure.Models.Enums;

namespace Identity.Infrastructure.Models;

/// <summary>
/// One row per login session/device rather than one refresh token per user — each login creates
/// a new installation, so a user can hold several concurrent sessions and any single one can be
/// revoked (logout) without killing the others. Password change/reset revokes all of them.
/// Deviates from the reference by storing a SHA-256 hash of the refresh token rather than the
/// raw value, so a DB read alone can't be replayed as a valid token.
/// </summary>
public class ApplicationUserInstallation
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ApplicationUserId { get; init; }
    public InstallationType InstallationType { get; init; }
    public string? PushToken { get; set; }

    public string? RefreshTokenHash { get; private set; }
    public DateTime? RefreshTokenExpiresAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

    public ApplicationUser ApplicationUser { get; init; } = default!;

    public bool HasActiveRefreshToken =>
        RefreshTokenHash is not null && RefreshTokenExpiresAtUtc is not null && RefreshTokenExpiresAtUtc > DateTime.UtcNow;

    public void SetRefreshToken(string tokenHash, DateTime expiresAtUtc)
    {
        RefreshTokenHash = tokenHash;
        RefreshTokenExpiresAtUtc = expiresAtUtc;
    }

    public void RemoveRefreshToken()
    {
        RefreshTokenHash = null;
        RefreshTokenExpiresAtUtc = null;
    }
}
