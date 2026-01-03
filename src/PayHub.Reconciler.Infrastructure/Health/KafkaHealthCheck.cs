using Confluent.Kafka;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayHub.Reconciler.Infrastructure.Configuration;

namespace PayHub.Reconciler.Infrastructure.Health;

/// <summary>
/// Health check for Kafka cluster connectivity
/// </summary>
public class KafkaHealthCheck : IHealthCheck
{
    private readonly KafkaOptions _options;
    private readonly ILogger<KafkaHealthCheck> _logger;

    public KafkaHealthCheck(
        IOptions<KafkaOptions> options,
        ILogger<KafkaHealthCheck> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var config = new AdminClientConfig
            {
                BootstrapServers = _options.BootstrapServers,
                SocketTimeoutMs = 5000
            };

            // Configure security if needed
            if (_options.SecurityProtocol != Configuration.SecurityProtocol.Plaintext)
            {
                config.SecurityProtocol = Enum.Parse<Confluent.Kafka.SecurityProtocol>(_options.SecurityProtocol.ToString());
                
                if (_options.SaslMechanism.HasValue)
                {
                    config.SaslMechanism = Enum.Parse<Confluent.Kafka.SaslMechanism>(_options.SaslMechanism.Value.ToString());
                    config.SaslUsername = _options.SaslUsername;
                    config.SaslPassword = _options.SaslPassword;
                }
            }

            using var adminClient = new AdminClientBuilder(config).Build();
            
            // Get cluster metadata with timeout
            var metadata = adminClient.GetMetadata(TimeSpan.FromSeconds(5));
            
            var brokerCount = metadata.Brokers.Count;
            var topicCount = metadata.Topics.Count;
            var controllerBrokerId = metadata.OriginatingBrokerId;

            return Task.FromResult(HealthCheckResult.Healthy(
                $"Kafka cluster is healthy. Brokers: {brokerCount}, Topics: {topicCount}, Controller: {controllerBrokerId}",
                new Dictionary<string, object>
                {
                    { "brokers", brokerCount },
                    { "topics", topicCount },
                    { "controllerBrokerId", controllerBrokerId },
                    { "bootstrapServers", _options.BootstrapServers },
                    { "groupId", _options.GroupId }
                }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kafka health check failed");
            return Task.FromResult(HealthCheckResult.Unhealthy(
                "Kafka cluster is unavailable",
                ex,
                new Dictionary<string, object>
                {
                    { "bootstrapServers", _options.BootstrapServers },
                    { "error", ex.Message }
                }));
        }
    }
}
