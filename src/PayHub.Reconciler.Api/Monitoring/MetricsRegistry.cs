using Prometheus;

namespace PayHub.Reconciler.Api.Monitoring;

public static class MetricsRegistry
{
    private static readonly Dictionary<string, Counter> _counters = new();
    private static readonly Dictionary<string, Histogram> _histograms = new();

    public static Counter GetOrCreateCounter(string name, string help, params string[] labelNames)
    {
        if (_counters.TryGetValue(name, out var counter))
        {
            return counter;
        }

        counter = Metrics.CreateCounter(name, help, new CounterConfiguration
        {
            LabelNames = labelNames
        });

        _counters[name] = counter;
        return counter;
    }

    public static Histogram GetOrCreateHistogram(string name, string help, params string[] labelNames)
    {
        if (_histograms.TryGetValue(name, out var histogram))
        {
            return histogram;
        }

        histogram = Metrics.CreateHistogram(name, help, new HistogramConfiguration
        {
            LabelNames = labelNames,
            Buckets = Histogram.ExponentialBuckets(0.001, 2, 10)
        });

        _histograms[name] = histogram;
        return histogram;
    }
}
