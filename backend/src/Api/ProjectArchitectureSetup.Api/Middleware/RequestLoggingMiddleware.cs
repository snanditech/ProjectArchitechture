using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProjectArchitectureSetup.Api.Configuration;

namespace ProjectArchitectureSetup.Api.Middleware;

public sealed class RequestLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger,
    ApplicationLoggingOptions options)
{
    public async Task Invoke(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        await next(context);

        stopwatch.Stop();

        var elapsedMs = stopwatch.ElapsedMilliseconds;
        var statusCode = context.Response.StatusCode;
        var level = statusCode >= 500 || elapsedMs >= options.SlowRequestThresholdMs
            ? LogLevel.Warning
            : LogLevel.Information;

        using (logger.BeginScope(BuildScope(context, elapsedMs)))
        {
            logger.Log(
                level,
                "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs} ms",
                context.Request.Method,
                context.Request.Path.Value,
                statusCode,
                elapsedMs);
        }
    }

    private static Dictionary<string, object?> BuildScope(HttpContext context, long elapsedMs)
    {
        return new Dictionary<string, object?>
        {
            ["ElapsedMs"] = elapsedMs,
            ["StatusCode"] = context.Response.StatusCode,
            ["UserId"] = context.User.Identity?.IsAuthenticated == true
                ? context.User.Identity.Name ?? context.User.FindFirst("preferred_username")?.Value
                : null
        };
    }
}
