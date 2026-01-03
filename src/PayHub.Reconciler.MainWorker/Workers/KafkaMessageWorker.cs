using PayHub.Reconciler.Domain.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace PayHub.Reconciler.MainWorker.Workers;

/// <summary>
/// Example Kafka consumer worker for processing messages
/// This demonstrates how to use the high-performance Kafka consumer infrastructure
/// </summary>
public class KafkaMessageWorker : BackgroundService
{
    private readonly IMessageConsumer<string, Dictionary<string, object>> _consumer;
    private readonly ILogger<KafkaMessageWorker> _logger;

    public KafkaMessageWorker(
        IMessageConsumer<string, Dictionary<string, object>> consumer,
        ILogger<KafkaMessageWorker> logger)
    {
        _consumer = consumer;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Kafka Message Worker starting");

        // Subscribe to topics
        var topics = new[] { "example-topic", "events-topic" };
        _consumer.Subscribe(topics);

        // Register message handler
        _consumer.OnMessageReceived += HandleMessageAsync;

        // Start consuming
        await _consumer.StartAsync(stoppingToken);

        _logger.LogInformation("Kafka Message Worker started and consuming from topics: {Topics}",
            string.Join(", ", topics));
    }

    private async Task HandleMessageAsync(string key, Dictionary<string, object> value, IDictionary<string, string> headers)
    {
        try
        {
            _logger.LogInformation("Processing message with key: {Key}", key);

            // Extract correlation ID from headers if present
            var correlationId = headers.TryGetValue("correlation-id", out var corrId) 
                ? corrId 
                : Guid.NewGuid().ToString();

            _logger.LogDebug("Message CorrelationId: {CorrelationId}", correlationId);

            // Process the message here
            // Example: Parse message, validate, store in database, call external API, etc.
            await ProcessBusinessLogicAsync(key, value, correlationId);

            _logger.LogInformation("Successfully processed message with key: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message with key: {Key}", key);
            // Implement your error handling strategy here:
            // - Dead letter queue
            // - Retry logic
            // - Alerting
            throw; // Re-throw to let Kafka handle retry/offset management
        }
    }

    private async Task ProcessBusinessLogicAsync(string key, Dictionary<string, object> message, string correlationId)
    {
        // Simulate processing
        await Task.Delay(100);

        // Your business logic here
        _logger.LogDebug("Processing business logic for message {Key} with {FieldCount} fields",
            key, message.Count);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Kafka Message Worker stopping");
        
        // Unsubscribe from message handler
        _consumer.OnMessageReceived -= HandleMessageAsync;

        await _consumer.StopAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
        
        _logger.LogInformation("Kafka Message Worker stopped");
    }
}
