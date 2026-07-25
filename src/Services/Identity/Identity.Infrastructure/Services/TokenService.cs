using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BuildingBlocks.Auth.Constants;
using BuildingBlocks.Auth.Options;
using Identity.Infrastructure.Data;
using Identity.Infrastructure.Managers;
using Identity.Infrastructure.Models;
using Identity.Infrastructure.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Infrastructure.Services;

public class TokenService(
    IdentityDbContext dbContext,
    ApplicationUserManager userManager,
    IOptions<JwtOptions> jwtOptions) : ITokenService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    /// <summary>Called on login — always opens a new session/installation, so a user can be
    /// logged in from several browsers/devices at once, each independently revocable.</summary>
    public async Task<AuthTokenResult> GenerateTokensAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var accessToken = await BuildAccessTokenAsync(user);
        var (rawRefreshToken, expiresAtUtc) = NewRefreshToken();

        var installation = new ApplicationUserInstallation
        {
            ApplicationUserId = user.Id,
            InstallationType = InstallationType.Web
        };
        installation.SetRefreshToken(Hash(rawRefreshToken), expiresAtUtc);

        dbContext.ApplicationUserInstallations.Add(installation);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new AuthTokenResult(accessToken.Token, accessToken.ExpiresAtUtc, rawRefreshToken, expiresAtUtc);
    }

    /// <summary>Rotates the refresh token in place on the same installation (unlike login, this
    /// doesn't open a new session — it's the same browser session continuing).</summary>
    public async Task<AuthTokenResult?> RefreshTokensAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var tokenHash = Hash(refreshToken);

        var installation = await dbContext.ApplicationUserInstallations
            .Include(i => i.ApplicationUser)
            .FirstOrDefaultAsync(i => i.RefreshTokenHash == tokenHash, cancellationToken);

        if (installation is null || !installation.HasActiveRefreshToken)
        {
            return null;
        }

        var (rawRefreshToken, expiresAtUtc) = NewRefreshToken();
        installation.SetRefreshToken(Hash(rawRefreshToken), expiresAtUtc);

        var accessToken = await BuildAccessTokenAsync(installation.ApplicationUser);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new AuthTokenResult(accessToken.Token, accessToken.ExpiresAtUtc, rawRefreshToken, expiresAtUtc);
    }

    /// <summary>Logs out a single session/device (the one that owns this refresh token).</summary>
    public async Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var tokenHash = Hash(refreshToken);

        var installation = await dbContext.ApplicationUserInstallations
            .FirstOrDefaultAsync(i => i.RefreshTokenHash == tokenHash, cancellationToken);

        if (installation is not null)
        {
            installation.RemoveRefreshToken();
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<(string Token, DateTime ExpiresAtUtc)> BuildAccessTokenAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var claims = await userManager.GetClaimsAsync(user);
        var permissionClaims = claims.Where(c => c.Type == PermissionClaimTypes.Permission);

        var expiresAtUtc = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpiryMinutes);

        var tokenClaims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        tokenClaims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        tokenClaims.AddRange(permissionClaims);

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: tokenClaims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }

    private (string RawToken, DateTime ExpiresAtUtc) NewRefreshToken()
    {
        var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var expiresAtUtc = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryDays);
        return (rawToken, expiresAtUtc);
    }

    private static string Hash(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}
