using Microsoft.AspNetCore.Authorization;

namespace BuildingBlocks.Auth.Authorization;

public class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}
