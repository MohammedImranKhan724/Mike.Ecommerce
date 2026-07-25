using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Identity.API.Auth.Register;

public record RegisterRequest(string Email, string Password, string FirstName, string LastName);

public class RegisterEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/register", async (RegisterRequest request, ISender sender) =>
        {
            var command = new RegisterCommand(request.Email, request.Password, request.FirstName, request.LastName);
            var result = await sender.Send(command);
            return Results.Created($"/auth/users/{result.UserId}", result);
        })
        .WithName("Register")
        .Produces<RegisterResult>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithTags("Auth");
    }
}
