using BuildingBlocks.CQRS;
using BuildingBlocks.Exceptions;
using BuildingBlocks.Extensions;
using FluentValidation;
using Identity.API.Dtos;
using Identity.Infrastructure.Data;
using Identity.Infrastructure.Managers;
using Identity.Infrastructure.Models;
using Identity.Infrastructure.Models.Enums;
using Identity.Infrastructure.Services;
using Microsoft.AspNetCore.Http;

namespace Identity.API.Auth.Login;

public record LoginCommand(string Email, string Password) : ICommand<AuthResponse>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginCommandHandler(
    ApplicationUserManager userManager,
    ITokenService tokenService,
    IdentityDbContext dbContext,
    IHttpContextAccessor httpContextAccessor)
    : ICommandHandler<LoginCommand, AuthResponse>
{
    private const string InvalidCredentialsMessage = "Invalid email or password.";

    public async Task<AuthResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(command.Email)
            ?? throw new BadRequestException(InvalidCredentialsMessage);

        if (await userManager.IsLockedOutAsync(user))
        {
            throw new BadRequestException("Account is locked due to multiple failed attempts. Please try again later.");
        }

        if (!await userManager.CheckPasswordAsync(user, command.Password))
        {
            await userManager.AccessFailedAsync(user);
            await RecordAuditAsync(user.Id, ApplicationUserAuditType.FailedLogin, cancellationToken);
            throw new BadRequestException(InvalidCredentialsMessage);
        }

        await userManager.ResetAccessFailedCountAsync(user);

        user.LastLoginAtUtc = DateTime.UtcNow;
        await userManager.UpdateAsync(user);

        var tokens = await tokenService.GenerateTokensAsync(user, cancellationToken);

        await RecordAuditAsync(user.Id, ApplicationUserAuditType.Login, cancellationToken);

        return new AuthResponse(tokens.AccessToken, tokens.AccessTokenExpiresAtUtc, tokens.RefreshToken, tokens.RefreshTokenExpiresAtUtc);
    }

    private async Task RecordAuditAsync(Guid userId, ApplicationUserAuditType type, CancellationToken cancellationToken)
    {
        var httpContext = httpContextAccessor.HttpContext;

        dbContext.ApplicationUserAudits.Add(new ApplicationUserAudit(type, httpContext.GetIpAddress(), httpContext.GetUserAgent())
        {
            ApplicationUserId = userId
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
