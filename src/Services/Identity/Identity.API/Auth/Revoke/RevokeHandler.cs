using BuildingBlocks.CQRS;
using FluentValidation;
using Identity.Infrastructure.Services;
using MediatR;

namespace Identity.API.Auth.Revoke;

public record RevokeCommand(string RefreshToken) : ICommand;

public class RevokeCommandValidator : AbstractValidator<RevokeCommand>
{
    public RevokeCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public class RevokeCommandHandler(ITokenService tokenService) : ICommandHandler<RevokeCommand>
{
    public async Task<Unit> Handle(RevokeCommand command, CancellationToken cancellationToken)
    {
        // Logs out just the one session/device that owns this refresh token — other active
        // installations for the same user are left untouched.
        await tokenService.RevokeRefreshTokenAsync(command.RefreshToken, cancellationToken);
        return Unit.Value;
    }
}
