using Microsoft.OpenApi.Models;
using Prometheus;

namespace PayHub.Reconciler.Api.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor()
                .AddEndpointsApiExplorer()
                .AddCustomOpenApi()
                .AddCustomRateLimiting()
                .AddCustomHealthChecks(configuration)
                .AddCustomAuthentication(configuration);

        return services;
    }

    private static IServiceCollection AddCustomOpenApi(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "PayHub.Reconciler API",
                Version = "v1",
                Description = "A modern .NET microservice template"
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }
}
