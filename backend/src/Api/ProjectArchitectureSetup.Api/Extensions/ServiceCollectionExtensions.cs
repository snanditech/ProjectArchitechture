using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using ProjectArchitectureSetup.Api.Configuration;
using ProjectArchitectureSetup.Application;
using ProjectArchitectureSetup.Infrastructure.AgentConnectivity;
using ProjectArchitectureSetup.Infrastructure.AgentConnectivity.Configuration;
using ProjectArchitectureSetup.Infrastructure.Persistence;
using ProjectArchitectureSetup.Infrastructure.Persistence.Configuration;

namespace ProjectArchitectureSetup.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var sqlOptions = BuildSqlDatabaseOptions(configuration);
        var databaseLogOptions =
            configuration.GetSection("ApplicationLogging:Database").Get<DatabaseLogOptions>()
            ?? new DatabaseLogOptions();
        var corsOptions =
            configuration.GetSection("Cors").Get<ApiCorsOptions>()
            ?? new ApiCorsOptions();
        var mcpOptions =
            configuration.GetSection("McpServer").Get<McpServerOptions>()
            ?? new McpServerOptions();

        services.AddApplicationServices();
        services.AddPersistenceInfrastructure(sqlOptions, databaseLogOptions);
        services.AddAgentConnectivityInfrastructure(mcpOptions);

        services.AddCors(options =>
        {
            options.AddPolicy("Frontend", policy =>
            {
                var origins = corsOptions.AllowedOrigins.Length == 0
                    ? ["http://localhost:4200"]
                    : corsOptions.AllowedOrigins;

                policy
                    .WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddMicrosoftIdentityWebApi(configuration.GetSection("AzureAd"));

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build());

        // Role policies are intentionally staged until role mappings are finalized.
        // services.AddAuthorization(options =>
        // {
        //     options.AddPolicy("CanManageWorkItems", policy => policy.RequireRole(ApplicationRoles.Contributor, ApplicationRoles.Administrator));
        // });

        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Project Architecture Setup API",
                Version = "v1",
                Description = "Angular + .NET Onion Architecture starter with Azure AD, Dapper, and MCP integration."
            });

            var securityScheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "JWT Bearer token issued by Microsoft Entra ID.",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            };

            options.AddSecurityDefinition("Bearer", securityScheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [securityScheme] = []
            });
        });

        return services;
    }

    private static SqlDatabaseOptions BuildSqlDatabaseOptions(IConfiguration configuration)
    {
        var options = configuration.GetSection("SqlDatabase").Get<SqlDatabaseOptions>() ?? new SqlDatabaseOptions();

        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return options;
        }

        return new SqlDatabaseOptions
        {
            ConnectionString = configuration.GetConnectionString("SqlDatabase") ?? string.Empty,
            InitializeSchemaOnStartup = options.InitializeSchemaOnStartup
        };
    }
}
