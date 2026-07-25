namespace Identity.Infrastructure.Models;

/// <summary>Records past password hashes so a user can't immediately reuse an old password.</summary>
public class ApplicationUserHistory(string passwordHash)
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ApplicationUserId { get; init; }
    public string PasswordHash { get; init; } = passwordHash;
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

    public ApplicationUser ApplicationUser { get; init; } = default!;
}
