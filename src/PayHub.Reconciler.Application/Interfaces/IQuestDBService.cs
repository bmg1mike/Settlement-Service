namespace PayHub.Reconciler.Application.Interfaces;

/// <summary>
/// Advanced QuestDB service interface with support for parallel query execution
/// and comprehensive query operations
/// </summary>
public interface IQuestDBService
{
    /// <summary>
    /// Executes a single query and returns typed results
    /// </summary>
    /// <typeparam name="T">The type to map results to</typeparam>
    /// <param name="query">SQL query to execute</param>
    /// <param name="parameters">Optional query parameters</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Query result with data and metadata</returns>
    Task<QueryResult<T>> ExecuteQueryAsync<T>(
        string query,
        object? parameters = null,
        CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Checks if QuestDB is healthy and responsive
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if healthy, false otherwise</returns>
    Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Represents a query request for batch execution
/// </summary>
public record QueryRequest
{
    public required string QueryId { get; init; }
    public required string Query { get; init; }
    public object? Parameters { get; init; }
}

/// <summary>
/// Represents a command request for batch execution
/// </summary>
public record CommandRequest
{
    public required string CommandId { get; init; }
    public required string Command { get; init; }
    public object? Parameters { get; init; }
}

/// <summary>
/// Result of a query operation with metadata
/// </summary>
/// <typeparam name="T">The type of data returned</typeparam>
public record QueryResult<T>
{
    public required bool Success { get; init; }
    public required IEnumerable<T> Data { get; init; }
    public required int Count { get; init; }
    public required long ExecutionTimeMs { get; init; }
    public string? ErrorMessage { get; init; }
    public string? QueryId { get; init; }
}

/// <summary>
/// Result of a batch query operation
/// </summary>
public record QueryBatchResult
{
    public required bool Success { get; init; }
    public required int TotalQueries { get; init; }
    public required int SuccessfulQueries { get; init; }
    public required int FailedQueries { get; init; }
    public required long TotalExecutionTimeMs { get; init; }
    public required IEnumerable<QueryResult<dynamic>> Results { get; init; }
}

/// <summary>
/// Result of a count operation
/// </summary>
public record CountResult
{
    public required bool Success { get; init; }
    public required long Count { get; init; }
    public required long ExecutionTimeMs { get; init; }
    public string? ErrorMessage { get; init; }
}

/// <summary>
/// Result of a scalar operation
/// </summary>
/// <typeparam name="T">The type of the scalar value</typeparam>
public record ScalarResult<T>
{
    public required bool Success { get; init; }
    public T? Value { get; init; }
    public required long ExecutionTimeMs { get; init; }
    public string? ErrorMessage { get; init; }
}

/// <summary>
/// Result of a command operation
/// </summary>
public record CommandResult
{
    public required bool Success { get; init; }
    public required int AffectedRows { get; init; }
    public required long ExecutionTimeMs { get; init; }
    public string? ErrorMessage { get; init; }
    public string? CommandId { get; init; }
}

/// <summary>
/// Result of a batch command operation
/// </summary>
public record CommandBatchResult
{
    public required bool Success { get; init; }
    public required int TotalCommands { get; init; }
    public required int SuccessfulCommands { get; init; }
    public required int FailedCommands { get; init; }
    public required int TotalAffectedRows { get; init; }
    public required long TotalExecutionTimeMs { get; init; }
    public required IEnumerable<CommandResult> Results { get; init; }
}
