namespace PayHub.Reconciler.Infrastructure.Configuration;

/// <summary>
/// Configuration options for Valkey (Redis) caching
/// </summary>
public class ValkeyOptions
{
    public const string SectionName = "Valkey";

    public string ConnectionString { get; set; } = "localhost:6379";
    public string? Password { get; set; }
    public int Database { get; set; } = 0;
    public bool AbortOnConnectFail { get; set; } = false;
    public int ConnectTimeout { get; set; } = 5000;
    public int SyncTimeout { get; set; } = 5000;
    public int ConnectRetry { get; set; } = 3;
    public int KeepAlive { get; set; } = 60;
    public bool AllowAdmin { get; set; } = false;
    public string? ClientName { get; set; } = "PayHub_Reconciler";
    public TimeSpan DefaultExpiration { get; set; } = TimeSpan.FromHours(1);
    public string KeyPrefix { get; set; } = "cpn:";
    public bool EnableLogging { get; set; } = true;
}
