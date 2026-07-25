using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Identity.API.Auth.Revoke;

public record RevokeRequest(string RefreshToken);

public class RevokeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/revoke", async (RevokeRequest request, ISender sender) =>
        {
            await sender.Send(new RevokeCommand(request.RefreshToken));
            return Results.NoContent();
        })
        .WithName("Revoke")
        .Produces(StatusCodes.Status204NoContent)
        .WithTags("Auth");
    }
}
