using Prometheus;
using System.Diagnostics;

namespace PayHub.Reconciler.Api.Monitoring;

public static class CustomMetrics
{
    private static readonly Histogram DatabaseOperationDuration = Metrics
        .CreateHistogram(
            "database_operation_duration_seconds",
            "Duration of database operations in seconds",
            new HistogramConfiguration
            {
                LabelNames = new[] { "operation", "table" },
                Buckets = Histogram.ExponentialBuckets(0.001, 2, 10)
            });

    private static readonly Counter ValidationFailures = Metrics
        .CreateCounter(
            "validation_failures_total",
            "Total number of validation failures",
            new CounterConfiguration
            {
                LabelNames = new[] { "validator", "property" }
            });

    private static readonly Gauge ConcurrentOperations = Metrics
        .CreateGauge(
            "concurrent_operations",
            "Number of concurrent operations",
            new GaugeConfiguration
            {
                LabelNames = new[] { "operation_type" }
            });

    public static IDisposable TrackDatabaseOperation(string operation, string table)
    {
        ConcurrentOperations.WithLabels($"db_{operation}").Inc();
        var timer = DatabaseOperationDuration.WithLabels(operation, table).NewTimer();
        
        return new OperationTracker(() =>
        {
            timer.Dispose();
            ConcurrentOperations.WithLabels($"db_{operation}").Dec();
        });
    }

    public static void RecordValidationFailure(string validatorName, string propertyName)
    {
        ValidationFailures.WithLabels(validatorName, propertyName).Inc();
    }

    public static IDisposable TrackOperation(string operationType)
    {
        ConcurrentOperations.WithLabels(operationType).Inc();
        return new OperationTracker(() => ConcurrentOperations.WithLabels(operationType).Dec());
    }

    private class OperationTracker : IDisposable
    {
        private readonly Action _onDispose;
        private bool _disposed;

        public OperationTracker(Action onDispose)
        {
            _onDispose = onDispose;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _onDispose?.Invoke();
                _disposed = true;
            }
        }
    }
}
