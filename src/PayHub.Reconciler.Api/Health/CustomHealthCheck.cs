using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace PayHub.Reconciler.Api.Health;

public class CustomHealthCheck : IHealthCheck
{
    private readonly ILogger<CustomHealthCheck> _logger;

    public CustomHealthCheck(ILogger<CustomHealthCheck> logger)
    {
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Add custom health check logic here
            // For example: check external service connectivity, cache availability, etc.
            
            await Task.Delay(10, cancellationToken); // Simulate async operation
            
            var isHealthy = true; // Replace with actual health check logic

            if (isHealthy)
            {
                return HealthCheckResult.Healthy("Service is running smoothly");
            }

            return HealthCheckResult.Degraded("Service is running but with warnings");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed");
            return HealthCheckResult.Unhealthy("Service is unhealthy", ex);
        }
    }
}
