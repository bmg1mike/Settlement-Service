using System.Text.Json;
using PayHub.Reconciler.Infrastructure.Configuration;
using PayHub.Reconciler.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace PayHub.Reconciler.Infrastructure.Caching;

/// <summary>
/// Valkey (Redis) distributed cache service implementation
/// </summary>
public class ValkeyService : ICacheService, IDisposable
{
    private readonly IConnectionMultiplexer _connection;
    private readonly IDatabase _database;
    private readonly ILogger<ValkeyService> _logger;
    private readonly ValkeyOptions _options;
    private bool _disposed;

    public ValkeyService(IOptions<ValkeyOptions> options, ILogger<ValkeyService> logger)
    {
        _options = options.Value;
        _logger = logger;

        try
        {
            var configurationOptions = ConfigurationOptions.Parse(_options.ConnectionString);
            configurationOptions.Password = _options.Password;
            configurationOptions.AbortOnConnectFail = _options.AbortOnConnectFail;
            configurationOptions.ConnectTimeout = _options.ConnectTimeout;
            configurationOptions.SyncTimeout = _options.SyncTimeout;
            configurationOptions.ConnectRetry = _options.ConnectRetry;
            configurationOptions.KeepAlive = _options.KeepAlive;
            configurationOptions.AllowAdmin = _options.AllowAdmin;
            configurationOptions.ClientName = _options.ClientName;

            _connection = ConnectionMultiplexer.Connect(configurationOptions);
            _database = _connection.GetDatabase(_options.Database);

            _connection.ConnectionFailed += (_, args) =>
            {
                _logger.LogError("Valkey connection failed: {EndPoint}, {FailureType}",
                    args.EndPoint, args.FailureType);
            };

            _connection.ConnectionRestored += (_, args) =>
            {
                _logger.LogInformation("Valkey connection restored: {EndPoint}",
                    args.EndPoint);
            };

            _logger.LogInformation("Valkey service initialized successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize Valkey service");
            throw;
        }
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var fullKey = GetFullKey(key);
            var value = await _database.StringGetAsync(fullKey);

            if (!value.HasValue)
                return null;

            return JsonSerializer.Deserialize<T>(value!);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cache key {Key}", key);
            return null;
        }
    }

    public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var fullKey = GetFullKey(key);
            var serializedValue = JsonSerializer.Serialize(value);
            var expirationTime = expiration ?? _options.DefaultExpiration;

            return await _database.StringSetAsync(fullKey, serializedValue, expirationTime);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache key {Key}", key);
            return false;
        }
    }

    public async Task<bool> RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var fullKey = GetFullKey(key);
            return await _database.KeyDeleteAsync(fullKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache key {Key}", key);
            return false;
        }
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var fullKey = GetFullKey(key);
            return await _database.KeyExistsAsync(fullKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking cache key existence {Key}", key);
            return false;
        }
    }

    public async Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
    {
        var cachedValue = await GetAsync<T>(key, cancellationToken);
        if (cachedValue != null)
            return cachedValue;

        var value = await factory();
        if (value != null)
        {
            await SetAsync(key, value, expiration, cancellationToken);
        }

        return value;
    }

    public async Task<long> RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
    {
        try
        {
            var fullPattern = GetFullKey(pattern);
            var server = _connection.GetServer(_connection.GetEndPoints().First());
            var keys = server.Keys(pattern: fullPattern).ToArray();

            if (keys.Length == 0)
                return 0;

            return await _database.KeyDeleteAsync(keys);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing keys by pattern {Pattern}", pattern);
            return 0;
        }
    }

    public async Task<long> IncrementAsync(string key, long value = 1, CancellationToken cancellationToken = default)
    {
        try
        {
            var fullKey = GetFullKey(key);
            return await _database.StringIncrementAsync(fullKey, value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error incrementing cache key {Key}", key);
            return 0;
        }
    }

    public async Task<bool> HashSetAsync<T>(string key, string field, T value, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var fullKey = GetFullKey(key);
            var serializedValue = JsonSerializer.Serialize(value);
            return await _database.HashSetAsync(fullKey, field, serializedValue);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting hash field {Field} in key {Key}", field, key);
            return false;
        }
    }

    public async Task<T?> HashGetAsync<T>(string key, string field, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var fullKey = GetFullKey(key);
            var value = await _database.HashGetAsync(fullKey, field);

            if (!value.HasValue)
                return null;

            return JsonSerializer.Deserialize<T>(value!);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting hash field {Field} from key {Key}", field, key);
            return null;
        }
    }

    private string GetFullKey(string key)
    {
        return $"{_options.KeyPrefix}{key}";
    }

    public void Dispose()
    {
        if (_disposed) return;

        try
        {
            _connection?.Dispose();
            _logger.LogInformation("Valkey service disposed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disposing Valkey service");
        }

        _disposed = true;
    }
}
