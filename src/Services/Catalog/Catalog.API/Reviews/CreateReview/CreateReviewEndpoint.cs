using Carter;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Catalog.API.Reviews.CreateReview;

public record CreateReviewRequest(int Rating, string? Comment);

public class CreateReviewEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/products/{productId:guid}/reviews", async (Guid productId, CreateReviewRequest request, ClaimsPrincipal user, ISender sender) =>
        {
            var customerId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var customerName = BuildCustomerName(user);

            var command = new CreateReviewCommand(productId, customerId, customerName, request.Rating, request.Comment);
            var result = await sender.Send(command);
            return Results.Created($"/products/{productId}/reviews/{result.Id}", result);
        })
        .RequireAuthorization()
        .WithName("CreateReview")
        .Produces<CreateReviewResult>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithTags("Reviews");
    }

    private static string BuildCustomerName(ClaimsPrincipal user)
    {
        var firstName = user.FindFirstValue(ClaimTypes.GivenName);
        var lastName = user.FindFirstValue(ClaimTypes.Surname);

        if (!string.IsNullOrWhiteSpace(firstName) || !string.IsNullOrWhiteSpace(lastName))
        {
            return $"{firstName} {lastName}".Trim();
        }

        return user.FindFirstValue(ClaimTypes.Email) ?? "Customer";
    }
}
