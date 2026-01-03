namespace PayHub.Reconciler.Infrastructure.Configuration;

/// <summary>
/// Configuration options for QuestDB time-series database
/// </summary>
public class QuestDBOptions
{
    public const string SectionName = "QuestDB";

    public string Host { get; set; } = "localhost";
    public int HttpPort { get; set; } = 9000;
    public int InfluxLineProtocolPort { get; set; } = 9009;
    public int PostgresPort { get; set; } = 8812;
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string Database { get; set; } = "qdb";
    public int CommandTimeout { get; set; } = 30;
    public int ConnectionTimeout { get; set; } = 15;
    public int MaxPoolSize { get; set; } = 100;
    public int MinPoolSize { get; set; } = 0;
    public bool Pooling { get; set; } = true;
    public int BatchSize { get; set; } = 1000;
    public bool EnableLogging { get; set; } = true;
}
