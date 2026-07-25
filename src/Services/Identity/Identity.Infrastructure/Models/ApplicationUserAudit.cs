using Identity.Infrastructure.Models.Enums;

namespace Identity.Infrastructure.Models;

public class ApplicationUserAudit(ApplicationUserAuditType type, string ipAddress, string userAgent)
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ApplicationUserId { get; init; }
    public ApplicationUserAuditType Type { get; init; } = type;
    public string IpAddress { get; init; } = ipAddress;
    public string UserAgent { get; init; } = userAgent;
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

    public ApplicationUser ApplicationUser { get; init; } = default!;
}
