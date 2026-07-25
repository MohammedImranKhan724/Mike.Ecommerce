using BuildingBlocks.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Exceptions.Handler;

public class CustomExceptionHandler(ILogger<CustomExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception: {ExceptionMessage}", exception.Message);

        var (title, statusCode, detail) = MapException(exception);

        var problemDetails = new ProblemDetails
        {
            Title = title,
            Detail = detail,
            Status = statusCode,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (exception is ValidationException validationException)
        {
            problemDetails.Extensions["validationErrors"] = validationException.Errors.Select(e => e.ErrorMessage);
        }

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static (string Title, int StatusCode, string Detail) MapException(Exception exception) =>
        exception switch
        {
            InternalServerException => (exception.Message, StatusCodes.Status500InternalServerError, exception.Message),
            ValidationException => ("Validation error", StatusCodes.Status400BadRequest, exception.Message),
            BadRequestException => (exception.Message, StatusCodes.Status400BadRequest, exception.Message),
            NotFoundException => (exception.Message, StatusCodes.Status404NotFound, exception.Message),
            ForbiddenException => (exception.Message, StatusCodes.Status403Forbidden, exception.Message),
            _ => ("Internal server error", StatusCodes.Status500InternalServerError, exception.Message)
        };
}
