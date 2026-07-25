using Microsoft.AspNetCore.Identity;

namespace Identity.Infrastructure.Models;

/// <summary>External login provider table (Google/Microsoft/etc.) — not wired to any provider
/// yet in this solution, but typed explicitly now so adding one later needs no schema change.</summary>
public class ApplicationUserLogin : IdentityUserLogin<Guid>;
