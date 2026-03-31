using System.Diagnostics;
using System.Text.Json;
using ProjectArchitectureSetup.Api.Configuration;

namespace ProjectArchitectureSetup.Api.Extensions;

public static class LoggingExtensions
{
    public static WebApplicationBuilder ConfigureApiLogging(this WebApplicationBuilder builder)
    {
        var applicationLoggingOptions =
            builder.Configuration.GetSection("ApplicationLogging").Get<ApplicationLoggingOptions>()
            ?? new ApplicationLoggingOptions();

        builder.Logging.ClearProviders();
        builder.Logging.Configure(logging =>
        {
            logging.ActivityTrackingOptions =
                ActivityTrackingOptions.TraceId |
                ActivityTrackingOptions.SpanId |
                ActivityTrackingOptions.ParentId;
        });

        if (applicationLoggingOptions.UseJsonConsole)
        {
            builder.Logging.AddJsonConsole(options =>
            {
                options.IncludeScopes = applicationLoggingOptions.IncludeScopes;
                options.UseUtcTimestamp = true;
                options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
                options.JsonWriterOptions = new JsonWriterOptions
                {
                    Indented = false
                };
            });
        }
        else
        {
            builder.Logging.AddSimpleConsole(options =>
            {
                options.IncludeScopes = applicationLoggingOptions.IncludeScopes;
                options.UseUtcTimestamp = true;
                options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ ";
                options.SingleLine = true;
            });
        }

        builder.Services.AddSingleton(applicationLoggingOptions);

        return builder;
    }
}
