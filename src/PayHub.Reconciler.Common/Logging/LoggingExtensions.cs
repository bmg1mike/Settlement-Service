using System.Diagnostics;

namespace PayHub.Reconciler.Common.Logging;

/// <summary>
/// Extension methods for enhanced logging capabilities
/// </summary>
public static class LoggingExtensions
{
    /// <summary>
    /// Logs an operation with structured data and correlation ID
    /// </summary>
    public static IDisposable? LogOperation(this ILogger logger, string operation, object? data = null)
    {
        var correlationId = Activity.Current?.Id ?? Guid.NewGuid().ToString();
        
        var scope = logger.BeginScope(new Dictionary<string, object>
        {
            ["Operation"] = operation,
            ["Timestamp"] = DateTime.UtcNow,
            ["CorrelationId"] = correlationId
        });

        if (data != null)
        {
            logger.LogInformation("Executing {Operation} with data: {@Data}", operation, data);
        }
        else
        {
            logger.LogInformation("Executing {Operation}", operation);
        }

        return scope;
    }

    /// <summary>
    /// Logs the duration of an operation
    /// </summary>
    public static async Task<T> LogDurationAsync<T>(
        this ILogger logger,
        string operation,
        Func<Task<T>> action)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = await action();
            stopwatch.Stop();
            
            logger.LogInformation(
                "{Operation} completed successfully in {Duration}ms",
                operation,
                stopwatch.ElapsedMilliseconds);
            
            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            
            logger.LogError(
                ex,
                "{Operation} failed after {Duration}ms",
                operation,
                stopwatch.ElapsedMilliseconds);
            
            throw;
        }
    }

    /// <summary>
    /// Logs with correlation ID from HTTP context
    /// </summary>
    public static void LogWithCorrelation(
        this ILogger logger,
        LogLevel logLevel,
        string message,
        params object[] args)
    {
        var correlationId = Activity.Current?.Id ?? "N/A";
        
        using (logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId
        }))
        {
            logger.Log(logLevel, message, args);
        }
    }
}
