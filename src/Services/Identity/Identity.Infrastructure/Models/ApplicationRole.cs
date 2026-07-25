using Microsoft.AspNetCore.Identity;

namespace Identity.Infrastructure.Models;

public class ApplicationRole : IdentityRole<Guid>
{
    public ApplicationRole()
    {
    }

    public ApplicationRole(string roleName) : base(roleName)
    {
    }
}

public static class ApplicationRoleNames
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
}
