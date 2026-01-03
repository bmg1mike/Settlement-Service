using System.Data;
using System.Diagnostics;
using System.Dynamic;
using PayHub.Reconciler.Infrastructure.Configuration;
using PayHub.Reconciler.Application.Interfaces;
using PayHub.Reconciler.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace PayHub.Reconciler.Infrastructure.TimeSeries;

/// <summary>
/// Advanced QuestDB service implementation with parallel query execution support
/// </summary>
public class QuestDBService : IQuestDBService
{
    private readonly ILogger<QuestDBService> _logger;
    private readonly QuestDBOptions _options;
    private readonly string _connectionString;

    public QuestDBService(
        IOptions<QuestDBOptions> options,
        ILogger<QuestDBService> logger)
    {
        _options = options.Value;
        _logger = logger;
        _connectionString = BuildConnectionString();
        
        _logger.LogInformation(
            "QuestDBService initialized - Host: {Host}, Port: {Port}, MaxPool: {MaxPool}",
            _options.Host,
            _options.PostgresPort,
            _options.MaxPoolSize);
    }

    private string BuildConnectionString()
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = _options.Host,
            Port = _options.PostgresPort,
            Database = _options.Database,
            CommandTimeout = _options.CommandTimeout,
            Timeout = _options.ConnectionTimeout,
            MaxPoolSize = _options.MaxPoolSize,
            MinPoolSize = _options.MinPoolSize,
            Pooling = _options.Pooling
        };

        if (!string.IsNullOrEmpty(_options.Username))
        {
            builder.Username = _options.Username;
        }

        if (!string.IsNullOrEmpty(_options.Password))
        {
            builder.Password = _options.Password;
        }

        return builder.ToString();
    }

    public async Task<QueryResult<T>> ExecuteQueryAsync<T>(
        string query,
        object? parameters = null,
        CancellationToken cancellationToken = default) where T : class
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            
            await using var command = new NpgsqlCommand(query, connection);
            AddParameters(command, parameters);

            var results = new List<T>();
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                var item = MapToObject<T>(reader);
                results.Add(item);
            }

            stopwatch.Stop();

            if (_options.EnableLogging)
            {
                _logger.LogDebug(
                    "Query executed successfully - Records: {Count}, Time: {Time}ms",
                    results.Count,
                    stopwatch.ElapsedMilliseconds);
            }

            return new QueryResult<T>
            {
                Success = true,
                Data = results,
                Count = results.Count,
                ExecutionTimeMs = stopwatch.ElapsedMilliseconds
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error executing query - Time: {Time}ms, Query: {Query}",
                stopwatch.ElapsedMilliseconds, query);

            return new QueryResult<T>
            {
                Success = false,
                Data = Enumerable.Empty<T>(),
                Count = 0,
                ExecutionTimeMs = stopwatch.ElapsedMilliseconds,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            
            await using var command = new NpgsqlCommand("SELECT 1", connection);
            var result = await command.ExecuteScalarAsync(cancellationToken);
            
            return result != null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "QuestDB health check failed");
            return false;
        }
    }

    private void AddParameters(NpgsqlCommand command, object? parameters)
    {
        if (parameters == null) return;

        var properties = parameters.GetType().GetProperties();
        foreach (var property in properties)
        {
            var value = property.GetValue(parameters) ?? DBNull.Value;
            command.Parameters.AddWithValue($"@{property.Name}", value);
        }
    }

    private T MapToObject<T>(IDataReader reader) where T : class
    {
        var obj = Activator.CreateInstance<T>();
        var properties = typeof(T).GetProperties();

        for (int i = 0; i < reader.FieldCount; i++)
        {
            var fieldName = reader.GetName(i);
            var property = properties.FirstOrDefault(p =>
                p.Name.Equals(fieldName, StringComparison.OrdinalIgnoreCase));

            if (property != null && !reader.IsDBNull(i) && property.CanWrite)
            {
                try
                {
                    var value = reader.GetValue(i);
                    var targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                    
                    if (value != null && value != DBNull.Value)
                    {
                        property.SetValue(obj, Convert.ChangeType(value, targetType));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex,
                        "Failed to map field {FieldName} to property {PropertyName}",
                        fieldName,
                        property.Name);
                }
            }
        }

        return obj;
    }

    private dynamic MapToDynamic(IDataReader reader)
    {
        var expandoObject = new ExpandoObject();
        var dictionary = (IDictionary<string, object?>)expandoObject;

        for (int i = 0; i < reader.FieldCount; i++)
        {
            var fieldName = reader.GetName(i);
            var value = reader.IsDBNull(i) ? null : reader.GetValue(i);
            dictionary[fieldName] = value;
        }

        return expandoObject;
    }
}
