using Refit;

namespace Shopping.Web.Services;

public static class ApiExceptionExtensions
{
    /// <summary>
    /// Every backend service (via BuildingBlocks' CustomExceptionHandler) returns errors as
    /// ProblemDetails with a human-readable Detail. Falls back to a generic message when the
    /// gateway itself failed (e.g. service unreachable) rather than a proxied API error.
    /// </summary>
    public static async Task<string> GetUserMessageAsync(this ApiException exception)
    {
        try
        {
            var problemDetails = await exception.GetContentAsAsync<Microsoft.AspNetCore.Mvc.ProblemDetails>();
            if (!string.IsNullOrWhiteSpace(problemDetails?.Detail))
            {
                return problemDetails.Detail;
            }
        }
        catch
        {
            // Content wasn't ProblemDetails JSON — fall through to the generic message.
        }

        return "Something went wrong. Please try again.";
    }
}
