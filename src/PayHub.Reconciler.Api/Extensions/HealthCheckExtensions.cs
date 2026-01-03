using Microsoft.Extensions.Diagnostics.HealthChecks;
using PayHub.Reconciler.Infrastructure.Persistence;

namespace PayHub.Reconciler.Api.Extensions;

public static class HealthCheckExtensions
{
    public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>()
            .AddSystemHealthChecks();

        return services;
    }

    private static IHealthChecksBuilder AddSystemHealthChecks(this IHealthChecksBuilder builder)
    {
        return builder.AddProcessAllocatedMemoryHealthCheck(
            maximumMegabytesAllocated: 1024,
            name: "Process Memory",
            failureStatus: HealthStatus.Degraded
        );
    }
}
