using BuildingBlocks.Auth.Constants;
using Carter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Identity.API.Auth.Me;

public record MeResponse(string UserId, string? Email, string? FirstName, string? LastName, List<string> Roles, List<string> Permissions);

public class MeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/auth/me", (ClaimsPrincipal user) =>
        {
            var response = new MeResponse(
                UserId: user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty,
                Email: user.FindFirstValue(ClaimTypes.Email),
                FirstName: user.FindFirstValue(ClaimTypes.GivenName),
                LastName: user.FindFirstValue(ClaimTypes.Surname),
                Roles: [.. user.FindAll(ClaimTypes.Role).Select(c => c.Value)],
                Permissions: [.. user.FindAll(PermissionClaimTypes.Permission).Select(c => c.Value)]);

            return Results.Ok(response);
        })
        .RequireAuthorization()
        .WithName("Me")
        .Produces<MeResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .WithTags("Auth");
    }
}
