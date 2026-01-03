namespace PayHub.Reconciler.Domain.Interfaces;

/// <summary>
/// Interface for time-series data operations (e.g., QuestDB)
/// </summary>
public interface ITimeSeriesRepository
{
    /// <summary>
    /// Inserts a single time-series data point
    /// </summary>
    Task<bool> InsertAsync<T>(string table, T data, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Inserts multiple time-series data points in batch
    /// </summary>
    Task<int> InsertBatchAsync<T>(string table, IEnumerable<T> data, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Executes a raw query and returns results
    /// </summary>
    Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Executes a raw query and returns the first result
    /// </summary>
    Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Executes a command (INSERT, UPDATE, DELETE) and returns affected rows
    /// </summary>
    Task<int> ExecuteAsync(string sql, object? parameters = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks database connectivity
    /// </summary>
    Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default);
}
