using ProjectArchitectureSetup.Api.Configuration;

namespace ProjectArchitectureSetup.Api.Middleware;

public sealed class CorrelationIdMiddleware(
    RequestDelegate next,
    ILogger<CorrelationIdMiddleware> logger,
    ApplicationLoggingOptions options)
{
    public async Task Invoke(HttpContext context)
    {
        var correlationId = context.Request.Headers[options.CorrelationIdHeader].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = Guid.NewGuid().ToString("N");
        }

        context.Items["CorrelationId"] = correlationId;
        context.Response.Headers[options.CorrelationIdHeader] = correlationId;

        var scopeState = new Dictionary<string, object?>
        {
            ["CorrelationId"] = correlationId,
            ["RequestPath"] = context.Request.Path.Value,
            ["HttpMethod"] = context.Request.Method
        };

        using (logger.BeginScope(scopeState))
        {
            await next(context);
        }
    }
}
