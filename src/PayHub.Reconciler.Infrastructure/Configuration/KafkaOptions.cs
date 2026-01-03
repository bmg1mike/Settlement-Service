namespace PayHub.Reconciler.Infrastructure.Configuration;

/// <summary>
/// Configuration options for Kafka messaging
/// </summary>
public class KafkaOptions
{
    public const string SectionName = "Kafka";

    public string BootstrapServers { get; set; } = "localhost:9092";
    public string GroupId { get; set; } = "company-reconciler";
    public string ClientId { get; set; } = "company-reconciler-client";
    public bool EnableAutoCommit { get; set; } = false;
    public int AutoCommitIntervalMs { get; set; } = 5000;
    public string AutoOffsetReset { get; set; } = "earliest";
    public int SessionTimeoutMs { get; set; } = 10000;
    public int MaxPollIntervalMs { get; set; } = 300000;
    public bool EnableIdempotence { get; set; } = true;
    public int MessageMaxBytes { get; set; } = 1048576; // 1MB
    public int RequestTimeoutMs { get; set; } = 30000;
    public int RetryBackoffMs { get; set; } = 100;
    public int MessageSendMaxRetries { get; set; } = 3;
    public string CompressionType { get; set; } = "snappy";
    public SecurityProtocol SecurityProtocol { get; set; } = SecurityProtocol.Plaintext;
    public SaslMechanism? SaslMechanism { get; set; }
    public string? SaslUsername { get; set; }
    public string? SaslPassword { get; set; }
    
    // High-performance consumer settings
    public int FetchMinBytes { get; set; } = 1;
    public int FetchWaitMaxMs { get; set; } = 500;
    public int MaxPartitionFetchBytes { get; set; } = 1048576; // 1MB
    public int PartitionAssignmentStrategy { get; set; } = 0; // RoundRobin
    public int ConsumerParallelism { get; set; } = Environment.ProcessorCount;
    public int BatchSize { get; set; } = 100;
    public int MaxDegreeOfParallelism { get; set; } = Environment.ProcessorCount * 2;
}

public enum SecurityProtocol
{
    Plaintext,
    Ssl,
    SaslPlaintext,
    SaslSsl
}

public enum SaslMechanism
{
    Plain,
    ScramSha256,
    ScramSha512,
    Gssapi
}
