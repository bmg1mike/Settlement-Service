using Microsoft.Extensions.Diagnostics.HealthChecks;
using PayHub.Reconciler.Infrastructure.Persistence;

namespace PayHub.Reconciler.Api.Health;

public static class HealthCheckBuilderExtensions
{
    public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>("Database")
            .AddCheck("Memory", () =>
            {
                var memoryInfo = GC.GetGCMemoryInfo();
                var memoryUsed = memoryInfo.HeapSizeBytes / 1024.0 / 1024.0;
                return memoryUsed < 1024
                    ? HealthCheckResult.Healthy($"Memory usage: {memoryUsed:N2} MB")
                    : HealthCheckResult.Degraded($"Memory usage too high: {memoryUsed:N2} MB");
            });

        return services;
    }
}
