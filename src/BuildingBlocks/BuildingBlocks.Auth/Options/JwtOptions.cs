using System.ComponentModel.DataAnnotations;

namespace BuildingBlocks.Auth.Options;

/// <summary>
/// Shared across Identity.API (issuer) and every resource service (validator only) — all
/// services must be configured with the identical Key/Issuer/Audience, since there is no
/// central STS in this solution; JWTs are self-contained and validated locally everywhere.
/// </summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public required string Key { get; init; }

    [Required]
    public required string Issuer { get; init; }

    [Required]
    public required string Audience { get; init; }

    public int AccessTokenExpiryMinutes { get; init; } = 15;

    public int RefreshTokenExpiryDays { get; init; } = 7;
}
