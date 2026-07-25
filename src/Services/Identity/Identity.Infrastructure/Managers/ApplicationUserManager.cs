using BuildingBlocks.Auth.Constants;
using Identity.Infrastructure.Data;
using Identity.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace Identity.Infrastructure.Managers;

public class ApplicationUserManager(
    IUserStore<ApplicationUser> store,
    IOptions<IdentityOptions> optionsAccessor,
    IPasswordHasher<ApplicationUser> passwordHasher,
    IEnumerable<IUserValidator<ApplicationUser>> userValidators,
    IEnumerable<IPasswordValidator<ApplicationUser>> passwordValidators,
    ILookupNormalizer keyNormalizer,
    IdentityErrorDescriber errors,
    IServiceProvider services,
    ILogger<UserManager<ApplicationUser>> logger,
    IdentityDbContext dbContext)
    : UserManager<ApplicationUser>(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
{
    private const int PasswordHistoryDepth = 5;

    public override async Task<IdentityResult> CreateAsync(ApplicationUser user, string password)
    {
        var result = await base.CreateAsync(user, password);

        if (result.Succeeded)
        {
            dbContext.ApplicationUserHistories.Add(new ApplicationUserHistory(user.PasswordHash!) { ApplicationUserId = user.Id });
            await dbContext.SaveChangesAsync();
        }

        return result;
    }

    public override async Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string currentPassword, string newPassword)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (await WasPasswordUsedBeforeAsync(user, newPassword))
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = nameof(ErrorDescriber.PasswordMismatch),
                Description = $"You cannot reuse one of your last {PasswordHistoryDepth} passwords."
            });
        }

        var result = await base.ChangePasswordAsync(user, currentPassword, newPassword);

        if (result.Succeeded)
        {
            await RecordPasswordHistoryAsync(user);
            await RevokeAllInstallationsAsync(user);
        }

        return result;
    }

    public override async Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string token, string newPassword)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (await WasPasswordUsedBeforeAsync(user, newPassword))
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = nameof(ErrorDescriber.PasswordMismatch),
                Description = $"You cannot reuse one of your last {PasswordHistoryDepth} passwords."
            });
        }

        var result = await base.ResetPasswordAsync(user, token, newPassword);

        if (result.Succeeded)
        {
            await RecordPasswordHistoryAsync(user);
            await RevokeAllInstallationsAsync(user);
        }

        return result;
    }

    public async Task ConfigurePermissionAsync(ApplicationUser user, string permission, bool isAllowed)
    {
        ArgumentNullException.ThrowIfNull(user);

        var claims = await GetClaimsAsync(user);
        var existing = claims.FirstOrDefault(c => c.Type == PermissionClaimTypes.Permission && c.Value == permission);

        if (isAllowed && existing is null)
        {
            await AddClaimAsync(user, new Claim(PermissionClaimTypes.Permission, permission));
        }
        else if (!isAllowed && existing is not null)
        {
            await RemoveClaimAsync(user, existing);
        }
    }

    /// <summary>Logs every session out — called on password change/reset so old credentials can't keep refreshing.</summary>
    public async Task RevokeAllInstallationsAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var installations = await dbContext.ApplicationUserInstallations
            .Where(i => i.ApplicationUserId == user.Id && i.RefreshTokenHash != null)
            .ToListAsync(cancellationToken);

        foreach (var installation in installations)
        {
            installation.RemoveRefreshToken();
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<bool> WasPasswordUsedBeforeAsync(ApplicationUser user, string newPassword)
    {
        var history = await dbContext.ApplicationUserHistories
            .Where(h => h.ApplicationUserId == user.Id)
            .OrderByDescending(h => h.CreatedAtUtc)
            .Take(PasswordHistoryDepth)
            .ToListAsync();

        return history.Any(h => PasswordHasher.VerifyHashedPassword(user, h.PasswordHash, newPassword) == PasswordVerificationResult.Success);
    }

    private async Task RecordPasswordHistoryAsync(ApplicationUser user)
    {
        dbContext.ApplicationUserHistories.Add(new ApplicationUserHistory(user.PasswordHash!) { ApplicationUserId = user.Id });

        var excess = await dbContext.ApplicationUserHistories
            .Where(h => h.ApplicationUserId == user.Id)
            .OrderByDescending(h => h.CreatedAtUtc)
            .Skip(PasswordHistoryDepth)
            .ToListAsync();

        if (excess.Count != 0)
        {
            dbContext.ApplicationUserHistories.RemoveRange(excess);
        }

        await dbContext.SaveChangesAsync();
    }
}
