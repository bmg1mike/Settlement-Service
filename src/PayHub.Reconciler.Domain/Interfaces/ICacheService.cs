namespace PayHub.Reconciler.Domain.Interfaces;

/// <summary>
/// Interface for distributed cache service (e.g., Valkey/Redis)
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Gets a value from cache
    /// </summary>
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Sets a value in cache with optional expiration
    /// </summary>
    Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Removes a value from cache
    /// </summary>
    Task<bool> RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a key exists in cache
    /// </summary>
    Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets or sets a value in cache using a factory function
    /// </summary>
    Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Removes multiple keys matching a pattern
    /// </summary>
    Task<long> RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default);

    /// <summary>
    /// Increments a counter in cache
    /// </summary>
    Task<long> IncrementAsync(string key, long value = 1, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets a hash field
    /// </summary>
    Task<bool> HashSetAsync<T>(string key, string field, T value, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Gets a hash field
    /// </summary>
    Task<T?> HashGetAsync<T>(string key, string field, CancellationToken cancellationToken = default) where T : class;
}
