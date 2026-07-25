using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Extensions;

public static class HttpContextExtensions
{
    public static string GetIpAddress(this HttpContext? context) =>
        context?.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    public static string GetUserAgent(this HttpContext? context) =>
        context?.Request.Headers.UserAgent.ToString() is { Length: > 0 } userAgent ? userAgent : "unknown";
}
