using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Channels;
using Confluent.Kafka;
using PayHub.Reconciler.Infrastructure.Configuration;
using PayHub.Reconciler.Domain.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace PayHub.Reconciler.Infrastructure.Messaging.Kafka;

/// <summary>
/// High-performance Kafka message consumer with parallel processing, batching, and backpressure handling
/// Designed for very high-volume message consumption with optimal throughput and resource utilization
/// </summary>
public class KafkaConsumer<TKey, TValue> : BackgroundService, IMessageConsumer<TKey, TValue>
{
    private readonly IConsumer<TKey, TValue> _consumer;
    private readonly ILogger<KafkaConsumer<TKey, TValue>> _logger;
    private readonly KafkaOptions _options;
    private readonly List<string> _topics = new();
    private readonly Channel<ConsumeResult<TKey, TValue>> _messageChannel;
    private readonly ConcurrentBag<Task> _processingTasks = new();
    private readonly SemaphoreSlim _semaphore;
    private bool _disposed;

    // Metrics
    private long _messagesConsumed;
    private long _messagesProcessed;
    private long _messagesFailed;
    private readonly Stopwatch _metricsStopwatch = Stopwatch.StartNew();

    public event Func<TKey, TValue, IDictionary<string, string>, Task>? OnMessageReceived;

    public KafkaConsumer(IOptions<KafkaOptions> options, ILogger<KafkaConsumer<TKey, TValue>> logger)
    {
        _options = options.Value;
        _logger = logger;

        // Create bounded channel for backpressure control
        var channelOptions = new BoundedChannelOptions(_options.BatchSize * 10)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = false,
            SingleWriter = true
        };
        _messageChannel = Channel.CreateBounded<ConsumeResult<TKey, TValue>>(channelOptions);

        // Semaphore for controlling parallel processing
        _semaphore = new SemaphoreSlim(_options.MaxDegreeOfParallelism);

        var config = new ConsumerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            GroupId = _options.GroupId,
            ClientId = _options.ClientId,
            EnableAutoCommit = _options.EnableAutoCommit,
            AutoCommitIntervalMs = _options.AutoCommitIntervalMs,
            AutoOffsetReset = Enum.Parse<AutoOffsetReset>(_options.AutoOffsetReset, true),
            SessionTimeoutMs = _options.SessionTimeoutMs,
            MaxPollIntervalMs = _options.MaxPollIntervalMs,
            EnablePartitionEof = false,
            AllowAutoCreateTopics = false,
            
            // High-performance settings
            FetchMinBytes = _options.FetchMinBytes,
            FetchWaitMaxMs = _options.FetchWaitMaxMs,
            MaxPartitionFetchBytes = _options.MaxPartitionFetchBytes,
            PartitionAssignmentStrategy = PartitionAssignmentStrategy.CooperativeSticky,
            EnableAutoOffsetStore = false, // Manual offset management for better control
            
            // Network optimization
            SocketKeepaliveEnable = true,
            SocketNagleDisable = true,
            
            // Consumer group settings for high throughput
            HeartbeatIntervalMs = 3000,
            CoordinatorQueryIntervalMs = 600000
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

        _consumer = new ConsumerBuilder<TKey, TValue>(config)
            .SetKeyDeserializer(new JsonDeserializer<TKey>())
            .SetValueDeserializer(new JsonDeserializer<TValue>())
            .SetErrorHandler((_, error) =>
            {
                _logger.LogError("Kafka consumer error: Code={Code}, Reason={Reason}, IsFatal={IsFatal}",
                    error.Code, error.Reason, error.IsFatal);
                
                if (error.IsFatal)
                {
                    _logger.LogCritical("Fatal Kafka error detected. Consumer may need to restart.");
                }
            })
            .SetPartitionsAssignedHandler((c, partitions) =>
            {
                _logger.LogInformation("Partitions assigned: {Partitions} (Total: {Count})",
                    string.Join(", ", partitions.Select(p => $"{p.Topic}[{p.Partition.Value}]")),
                    partitions.Count);
            })
            .SetPartitionsRevokedHandler((c, partitions) =>
            {
                _logger.LogInformation("Partitions revoked: {Partitions}",
                    string.Join(", ", partitions.Select(p => $"{p.Topic}[{p.Partition.Value}]")));
            })
            .SetPartitionsLostHandler((c, partitions) =>
            {
                _logger.LogWarning("Partitions lost: {Partitions}",
                    string.Join(", ", partitions.Select(p => $"{p.Topic}[{p.Partition.Value}]")));
            })
            .SetOffsetsCommittedHandler((c, offsets) =>
            {
                if (offsets.Error.IsError)
                {
                    _logger.LogError("Offset commit error: {Error}", offsets.Error.Reason);
                }
            })
            .SetStatisticsHandler((c, json) =>
            {
                // Log statistics periodically for monitoring
                _logger.LogDebug("Kafka consumer statistics: {Statistics}", json);
            })
            .Build();

        _logger.LogInformation("High-performance Kafka consumer initialized for group {GroupId} with {Parallelism} parallel workers",
            _options.GroupId, _options.MaxDegreeOfParallelism);
    }

    public void Subscribe(IEnumerable<string> topics)
    {
        _topics.Clear();
        _topics.AddRange(topics);
        _consumer.Subscribe(_topics);
        _logger.LogInformation("Subscribed to topics: {Topics}", string.Join(", ", _topics));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting high-performance Kafka consumer background service");

        // Start parallel message processors
        var processorTasks = new List<Task>();
        for (int i = 0; i < _options.ConsumerParallelism; i++)
        {
            processorTasks.Add(MessageProcessorAsync(i, stoppingToken));
        }

        // Start metrics reporter
        var metricsTask = ReportMetricsAsync(stoppingToken);

        try
        {
            // Main consumption loop
            await ConsumeMessagesAsync(stoppingToken);
        }
        finally
        {
            _logger.LogInformation("Kafka consumer background service stopping. Waiting for processors to complete...");
            
            // Signal channel completion
            _messageChannel.Writer.Complete();
            
            // Wait for all processors to finish
            await Task.WhenAll(processorTasks);
            await metricsTask;
            
            _logger.LogInformation("All message processors stopped");
        }
    }

    private async Task ConsumeMessagesAsync(CancellationToken stoppingToken)
    {
        var batchBuffer = new List<ConsumeResult<TKey, TValue>>(_options.BatchSize);
        var batchStopwatch = Stopwatch.StartNew();

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Consume message with timeout
                    var consumeResult = _consumer.Consume(TimeSpan.FromMilliseconds(100));

                    if (consumeResult?.Message == null)
                    {
                        // Check if we have pending messages to commit
                        if (batchBuffer.Any() && batchStopwatch.ElapsedMilliseconds > 1000)
                        {
                            await CommitBatchAsync(batchBuffer, stoppingToken);
                            batchBuffer.Clear();
                            batchStopwatch.Restart();
                        }
                        continue;
                    }

                    Interlocked.Increment(ref _messagesConsumed);

                    _logger.LogDebug("Consumed message from {Topic} partition {Partition} at offset {Offset}",
                        consumeResult.Topic, consumeResult.Partition.Value, consumeResult.Offset.Value);

                    // Add to channel for processing
                    await _messageChannel.Writer.WriteAsync(consumeResult, stoppingToken);

                    // Add to batch for commit
                    batchBuffer.Add(consumeResult);

                    // Commit batch when size threshold is reached
                    if (batchBuffer.Count >= _options.BatchSize)
                    {
                        await CommitBatchAsync(batchBuffer, stoppingToken);
                        batchBuffer.Clear();
                        batchStopwatch.Restart();
                    }
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Error consuming message: {Error}", ex.Error.Reason);
                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("Kafka consumer operation cancelled");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error in Kafka consumer");
                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
            }

            // Commit any remaining messages
            if (batchBuffer.Any())
            {
                await CommitBatchAsync(batchBuffer, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Fatal error in message consumption loop");
            throw;
        }
    }

    private async Task MessageProcessorAsync(int workerId, CancellationToken stoppingToken)
    {
        _logger.LogInformation("Message processor {WorkerId} started", workerId);

        try
        {
            await foreach (var message in _messageChannel.Reader.ReadAllAsync(stoppingToken))
            {
                await _semaphore.WaitAsync(stoppingToken);

                // Process in background to maintain throughput
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await ProcessMessageAsync(message, stoppingToken);
                        Interlocked.Increment(ref _messagesProcessed);
                    }
                    catch (Exception ex)
                    {
                        Interlocked.Increment(ref _messagesFailed);
                        _logger.LogError(ex, "Error processing message from {Topic} partition {Partition} offset {Offset}",
                            message.Topic, message.Partition.Value, message.Offset.Value);
                    }
                    finally
                    {
                        _semaphore.Release();
                    }
                }, stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Message processor {WorkerId} cancelled", workerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in message processor {WorkerId}", workerId);
        }
        finally
        {
            _logger.LogInformation("Message processor {WorkerId} stopped", workerId);
        }
    }

    private async Task ProcessMessageAsync(ConsumeResult<TKey, TValue> consumeResult, CancellationToken cancellationToken)
    {
        // Extract headers
        var headers = new Dictionary<string, string>();
        if (consumeResult.Message.Headers != null)
        {
            foreach (var header in consumeResult.Message.Headers)
            {
                headers[header.Key] = System.Text.Encoding.UTF8.GetString(header.GetValueBytes());
            }
        }

        // Invoke message handler
        if (OnMessageReceived != null)
        {
            await OnMessageReceived.Invoke(
                consumeResult.Message.Key,
                consumeResult.Message.Value,
                headers);
        }
    }

    private Task CommitBatchAsync(List<ConsumeResult<TKey, TValue>> batch, CancellationToken cancellationToken)
    {
        if (!batch.Any() || _options.EnableAutoCommit)
        {
            return Task.CompletedTask;
        }

        try
        {
            // Commit the last offset of each partition in the batch
            var partitionOffsets = batch
                .GroupBy(m => new { m.Topic, m.Partition })
                .Select(g => new TopicPartitionOffset(
                    g.Key.Topic,
                    g.Key.Partition,
                    g.Max(m => m.Offset) + 1)) // +1 because we commit the next offset to read
                .ToList();

            _consumer.Commit(partitionOffsets);

            _logger.LogDebug("Committed {Count} offsets across {Partitions} partitions",
                batch.Count, partitionOffsets.Count);
            
            return Task.CompletedTask;
        }
        catch (KafkaException ex)
        {
            _logger.LogError(ex, "Failed to commit batch of {Count} messages", batch.Count);
            return Task.CompletedTask;
        }
    }

    private async Task ReportMetricsAsync(CancellationToken stoppingToken)
    {
        var reportInterval = TimeSpan.FromMinutes(1);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(reportInterval, stoppingToken);

            var consumed = Interlocked.Read(ref _messagesConsumed);
            var processed = Interlocked.Read(ref _messagesProcessed);
            var failed = Interlocked.Read(ref _messagesFailed);
            var elapsedSeconds = _metricsStopwatch.Elapsed.TotalSeconds;

            var consumeRate = consumed / elapsedSeconds;
            var processRate = processed / elapsedSeconds;

            _logger.LogInformation(
                "Kafka Consumer Metrics - Consumed: {Consumed} ({ConsumeRate:F2}/s), Processed: {Processed} ({ProcessRate:F2}/s), Failed: {Failed}, Pending: {Pending}",
                consumed, consumeRate, processed, processRate, failed, consumed - processed);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping Kafka consumer");
        await base.StopAsync(cancellationToken);
    }

    public override void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        try
        {
            _consumer?.Close();
            _consumer?.Dispose();
            _semaphore?.Dispose();
            _logger.LogInformation("Kafka consumer disposed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disposing Kafka consumer");
        }

        _disposed = true;
        base.Dispose();
    }

    Task IMessageConsumer<TKey, TValue>.StartAsync(CancellationToken cancellationToken)
    {
        return StartAsync(cancellationToken);
    }

    Task IMessageConsumer<TKey, TValue>.StopAsync(CancellationToken cancellationToken)
    {
        return StopAsync(cancellationToken);
    }
}

/// <summary>
/// Custom JSON deserializer for Kafka messages with optimized performance
/// </summary>
internal class JsonDeserializer<T> : IDeserializer<T>
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
    {
        if (isNull || data.IsEmpty)
        {
            return default!;
        }

        return JsonSerializer.Deserialize<T>(data, _options)!;
    }
}
