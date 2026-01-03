using Prometheus;

namespace PayHub.Reconciler.Api.Extensions;

public static class MetricsExtensions
{
    private static readonly Counter RequestCount = Metrics
        .CreateCounter("http_requests_total", "Total HTTP requests",
            new CounterConfiguration
            {
                LabelNames = new[] { "method", "endpoint", "status_code" }
            });

    private static readonly Histogram RequestDuration = Metrics
        .CreateHistogram("http_request_duration_seconds", "HTTP request duration in seconds",
            new HistogramConfiguration
            {
                LabelNames = new[] { "method", "endpoint" },
                Buckets = Histogram.ExponentialBuckets(0.001, 2, 10)
            });

    public static IServiceCollection AddCustomMetrics(this IServiceCollection services)
    {
        // Register Prometheus metrics
        return services;
    }

    public static IApplicationBuilder UseCustomMetrics(this IApplicationBuilder app)
    {
        app.Use(async (context, next) =>
        {
            var path = context.Request.Path.Value ?? "/";
            var method = context.Request.Method;

            // Skip metrics for certain endpoints
            if (path.StartsWith("/metrics") || path.StartsWith("/health"))
            {
                await next();
                return;
            }

            using (RequestDuration.WithLabels(method, path).NewTimer())
            {
                await next();
            }

            var statusCode = context.Response.StatusCode.ToString();
            RequestCount.WithLabels(method, path, statusCode).Inc();
        });

        return app;
    }
}
