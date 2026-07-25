using BuildingBlocks.CQRS;
using BuildingBlocks.Exceptions;
using FluentValidation;
using Identity.API.Dtos;
using Identity.Infrastructure.Services;

namespace Identity.API.Auth.RefreshToken;

public record RefreshTokenCommand(string RefreshToken) : ICommand<AuthResponse>;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public class RefreshTokenCommandHandler(ITokenService tokenService)
    : ICommandHandler<RefreshTokenCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var tokens = await tokenService.RefreshTokensAsync(command.RefreshToken, cancellationToken)
            ?? throw new BadRequestException("Refresh token is invalid, expired, or has already been used.");

        return new AuthResponse(tokens.AccessToken, tokens.AccessTokenExpiresAtUtc, tokens.RefreshToken, tokens.RefreshTokenExpiresAtUtc);
    }
}
