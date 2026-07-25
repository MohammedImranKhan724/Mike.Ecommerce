using Microsoft.AspNetCore.Identity;

namespace Identity.Infrastructure.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAtUtc { get; set; }

    public List<ApplicationUserHistory> PasswordHistory { get; set; } = [];
    public List<ApplicationUserAudit> Audits { get; set; } = [];
    public List<ApplicationUserInstallation> Installations { get; set; } = [];
}
