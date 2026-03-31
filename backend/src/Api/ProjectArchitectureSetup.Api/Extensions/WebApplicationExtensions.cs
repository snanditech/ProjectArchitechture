using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using ProjectArchitectureSetup.Api.Middleware;
using ProjectArchitectureSetup.Infrastructure.Persistence.Database;

namespace ProjectArchitectureSetup.Api.Extensions;

public static class WebApplicationExtensions
{
    public static async Task<WebApplication> InitializeApiAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var schemaInitializer = scope.ServiceProvider.GetRequiredService<SqlSchemaInitializer>();
        await schemaInitializer.InitializeAsync(CancellationToken.None);

        return app;
    }

    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseHttpsRedirection();
        app.UseCors("Frontend");
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapGet("/health", [AllowAnonymous] () =>
        {
            return Results.Ok(new
            {
                status = "Healthy",
                service = "ProjectArchitectureSetup.Api",
                traceId = Activity.Current?.TraceId.ToString(),
                utcTimestamp = DateTimeOffset.UtcNow
            });
        });

        app.MapControllers();

        return app;
    }
}
