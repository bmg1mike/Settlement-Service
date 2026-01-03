using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using Confluent.Kafka;
using PayHub.Reconciler.Infrastructure.Configuration;
using PayHub.Reconciler.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace PayHub.Reconciler.Infrastructure.Messaging.Kafka;

/// <summary>
/// High-performance Kafka message producer with connection pooling, batching, and retry logic
/// Optimized for high-throughput message production with minimal latency
/// </summary>
public class KafkaProducer<TKey, TValue> : IMessageProducer<TKey, TValue>, IDisposable
{
    private readonly IProducer<TKey, TValue> _producer;
    private readonly ILogger<KafkaProducer<TKey, TValue>> _logger;
    private readonly KafkaOptions _options;
    private bool _disposed;

    // Metrics
    private long _messagesProduced;
    private long _messagesFailed;
    private readonly Stopwatch _metricsStopwatch = Stopwatch.StartNew();
    private readonly ConcurrentDictionary<string, long> _topicMetrics = new();

    public KafkaProducer(IOptions<KafkaOptions> options, ILogger<KafkaProducer<TKey, TValue>> logger)
    {
        _options = options.Value;
        _logger = logger;

        var config = new ProducerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            ClientId = _options.ClientId,
            EnableIdempotence = _options.EnableIdempotence,
            MessageMaxBytes = _options.MessageMaxBytes,
            RequestTimeoutMs = _options.RequestTimeoutMs,
            RetryBackoffMs = _options.RetryBackoffMs,
            MessageSendMaxRetries = _options.MessageSendMaxRetries,
            CompressionType = Enum.Parse<CompressionType>(_options.CompressionType, true),
            
            // Performance optimizations
            Acks = Acks.All, // Ensure durability
            LingerMs = 10, // Small linger for batching while maintaining low latency
            BatchSize = 16384, // 16KB batches
            BatchNumMessages = 1000,
            QueueBufferingMaxMessages = 100000,
            QueueBufferingMaxKbytes = 1048576, // 1GB
            MessageCopyMaxBytes = 65535,
            
            // Network optimizations
            SocketKeepaliveEnable = true,
            SocketNagleDisable = true,
            
            // Timeout settings
            MessageTimeoutMs = 300000, // 5 minutes
            
            // Partitioning
            Partitioner = Confluent.Kafka.Partitioner.ConsistentRandom,
            
            // Statistics
            StatisticsIntervalMs = 0 // Disable statistics for production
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

        _producer = new ProducerBuilder<TKey, TValue>(config)
            .SetKeySerializer(new JsonSerializer<TKey>())
            .SetValueSerializer(new JsonSerializer<TValue>())
            .SetErrorHandler((_, error) =>
            {
                _logger.LogError("Kafka producer error: Code={Code}, Reason={Reason}, IsFatal={IsFatal}",
                    error.Code, error.Reason, error.IsFatal);
                
                if (error.IsFatal)
                {
                    _logger.LogCritical("Fatal Kafka producer error detected");
                }
            })
            .SetLogHandler((_, logMessage) =>
            {
                var logLevel = logMessage.Level switch
                {
                    SyslogLevel.Emergency or SyslogLevel.Alert or SyslogLevel.Critical => LogLevel.Critical,
                    SyslogLevel.Error => LogLevel.Error,
                    SyslogLevel.Warning => LogLevel.Warning,
                    SyslogLevel.Notice or SyslogLevel.Info => LogLevel.Information,
                    _ => LogLevel.Debug
                };
                
                _logger.Log(logLevel, "Kafka: {Message}", logMessage.Message);
            })
            .Build();

        _logger.LogInformation("High-performance Kafka producer initialized for {BootstrapServers}", _options.BootstrapServers);
        
        // Start metrics reporter
        _ = ReportMetricsAsync();
    }

    public async Task<bool> ProduceAsync(string topic, TKey key, TValue value, CancellationToken cancellationToken = default)
    {
        return await ProduceAsync(topic, key, value, null, cancellationToken);
    }

    public async Task<bool> ProduceAsync(string topic, TKey key, TValue value, IDictionary<string, string>? headers, CancellationToken cancellationToken = default)
    {
        try
        {
            var message = new Message<TKey, TValue>
            {
                Key = key,
                Value = value,
                Timestamp = new Timestamp(DateTime.UtcNow)
            };

            if (headers != null && headers.Any())
            {
                message.Headers = new Headers();
                foreach (var header in headers)
                {
                    message.Headers.Add(header.Key, System.Text.Encoding.UTF8.GetBytes(header.Value));
                }
            }

            var result = await _producer.ProduceAsync(topic, message, cancellationToken);

            Interlocked.Increment(ref _messagesProduced);
            _topicMetrics.AddOrUpdate(topic, 1, (_, count) => count + 1);

            _logger.LogDebug("Message produced to {Topic} partition {Partition} at offset {Offset}",
                result.Topic, result.Partition.Value, result.Offset.Value);

            return true;
        }
        catch (ProduceException<TKey, TValue> ex)
        {
            Interlocked.Increment(ref _messagesFailed);
            _logger.LogError(ex, "Failed to produce message to topic {Topic}. Error: {Error}",
                topic, ex.Error.Reason);
            return false;
        }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _messagesFailed);
            _logger.LogError(ex, "Unexpected error producing message to topic {Topic}", topic);
            return false;
        }
    }

    public async Task<int> ProduceBatchAsync(string topic, IEnumerable<(TKey Key, TValue Value)> messages, CancellationToken cancellationToken = default)
    {
        var successCount = 0;
        var failureCount = 0;
        var tasks = new List<Task<DeliveryResult<TKey, TValue>>>();
        var batchStopwatch = Stopwatch.StartNew();

        try
        {
            foreach (var (key, value) in messages)
            {
                var message = new Message<TKey, TValue>
                {
                    Key = key,
                    Value = value,
                    Timestamp = new Timestamp(DateTime.UtcNow)
                };

                tasks.Add(_producer.ProduceAsync(topic, message, cancellationToken));

                // Process in micro-batches to prevent memory buildup
                if (tasks.Count >= 1000)
                {
                    var results = await Task.WhenAll(tasks);
                    successCount += results.Length;
                    tasks.Clear();
                }
            }

            // Process remaining messages
            if (tasks.Any())
            {
                var results = await Task.WhenAll(tasks);
                successCount += results.Length;
            }

            Interlocked.Add(ref _messagesProduced, successCount);
            _topicMetrics.AddOrUpdate(topic, successCount, (_, count) => count + successCount);

            batchStopwatch.Stop();
            _logger.LogInformation(
                "Batch produced {Count} messages to topic {Topic} in {ElapsedMs}ms ({Rate:F2} msgs/sec)",
                successCount, topic, batchStopwatch.ElapsedMilliseconds,
                successCount / batchStopwatch.Elapsed.TotalSeconds);

            return successCount;
        }
        catch (Exception ex)
        {
            failureCount = tasks.Count - successCount;
            Interlocked.Add(ref _messagesFailed, failureCount);
            
            _logger.LogError(ex, 
                "Error producing batch to topic {Topic}. Successfully sent {Success}, Failed {Failed}",
                topic, successCount, failureCount);
            
            return successCount;
        }
    }

    /// <summary>
    /// Fire-and-forget produce with callback handling
    /// Use for maximum throughput when delivery confirmation is not critical
    /// </summary>
    public void ProduceFireAndForget(string topic, TKey key, TValue value, IDictionary<string, string>? headers = null)
    {
        try
        {
            var message = new Message<TKey, TValue>
            {
                Key = key,
                Value = value,
                Timestamp = new Timestamp(DateTime.UtcNow)
            };

            if (headers != null && headers.Any())
            {
                message.Headers = new Headers();
                foreach (var header in headers)
                {
                    message.Headers.Add(header.Key, System.Text.Encoding.UTF8.GetBytes(header.Value));
                }
            }

            _producer.Produce(topic, message, deliveryReport =>
            {
                if (deliveryReport.Error.IsError)
                {
                    Interlocked.Increment(ref _messagesFailed);
                    _logger.LogError("Failed to deliver message to {Topic}: {Error}",
                        deliveryReport.Topic, deliveryReport.Error.Reason);
                }
                else
                {
                    Interlocked.Increment(ref _messagesProduced);
                    _topicMetrics.AddOrUpdate(topic, 1, (_, count) => count + 1);
                    
                    _logger.LogDebug("Message delivered to {Topic} partition {Partition} at offset {Offset}",
                        deliveryReport.Topic, deliveryReport.Partition.Value, deliveryReport.Offset.Value);
                }
            });
        }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _messagesFailed);
            _logger.LogError(ex, "Error in fire-and-forget produce to topic {Topic}", topic);
        }
    }

    private async Task ReportMetricsAsync()
    {
        var reportInterval = TimeSpan.FromMinutes(1);

        while (!_disposed)
        {
            await Task.Delay(reportInterval);

            var produced = Interlocked.Read(ref _messagesProduced);
            var failed = Interlocked.Read(ref _messagesFailed);
            var elapsedSeconds = _metricsStopwatch.Elapsed.TotalSeconds;
            var produceRate = produced / elapsedSeconds;

            var topicStats = string.Join(", ", 
                _topicMetrics
                    .OrderByDescending(x => x.Value)
                    .Take(5)
                    .Select(x => $"{x.Key}:{x.Value}"));

            _logger.LogInformation(
                "Kafka Producer Metrics - Produced: {Produced} ({Rate:F2}/s), Failed: {Failed}, Top Topics: [{Topics}]",
                produced, produceRate, failed, topicStats);
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        try
        {
            // Flush all pending messages with timeout
            var remaining = _producer.Flush(TimeSpan.FromSeconds(30));
            
            if (remaining > 0)
            {
                _logger.LogWarning("Producer disposed with {Remaining} messages still in queue", remaining);
            }

            _producer?.Dispose();
            
            var produced = Interlocked.Read(ref _messagesProduced);
            var failed = Interlocked.Read(ref _messagesFailed);
            
            _logger.LogInformation(
                "Kafka producer disposed. Total produced: {Produced}, Failed: {Failed}",
                produced, failed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disposing Kafka producer");
        }

        _disposed = true;
    }
}

/// <summary>
/// Custom JSON serializer for Kafka messages with optimized performance
/// </summary>
internal class JsonSerializer<T> : ISerializer<T>
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public byte[] Serialize(T data, SerializationContext context)
    {
        if (data == null)
        {
            return Array.Empty<byte>();
        }

        return JsonSerializer.SerializeToUtf8Bytes(data, _options);
    }
}
