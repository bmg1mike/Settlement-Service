using System.Data;
using System.Text;
using PayHub.Reconciler.Infrastructure.Configuration;
using PayHub.Reconciler.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace PayHub.Reconciler.Infrastructure.TimeSeries;

/// <summary>
/// QuestDB time-series repository implementation using PostgreSQL wire protocol
/// </summary>
public class QuestDBRepository : ITimeSeriesRepository, IDisposable
{
    private readonly ILogger<QuestDBRepository> _logger;
    private readonly QuestDBOptions _options;
    private readonly string _connectionString;
    private bool _disposed;

    public QuestDBRepository(IOptions<QuestDBOptions> options, ILogger<QuestDBRepository> logger)
    {
        _options = options.Value;
        _logger = logger;

        _connectionString = BuildConnectionString();
        _logger.LogInformation("QuestDB repository initialized for {Host}:{Port}", _options.Host, _options.PostgresPort);
    }

    private string BuildConnectionString()
    {
        var builder = new StringBuilder();
        builder.Append($"Host={_options.Host};");
        builder.Append($"Port={_options.PostgresPort};");
        builder.Append($"Database={_options.Database};");
        builder.Append($"Command Timeout={_options.CommandTimeout};");
        builder.Append($"Timeout={_options.ConnectionTimeout};");
        builder.Append($"MaxPoolSize={_options.MaxPoolSize};");
        builder.Append($"MinPoolSize={_options.MinPoolSize};");
        builder.Append($"Pooling={_options.Pooling};");

        if (!string.IsNullOrEmpty(_options.Username))
        {
            builder.Append($"Username={_options.Username};");
        }

        if (!string.IsNullOrEmpty(_options.Password))
        {
            builder.Append($"Password={_options.Password};");
        }

        return builder.ToString();
    }

    private async Task<NpgsqlConnection> GetConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    public async Task<bool> InsertAsync<T>(string table, T data, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            await using var connection = await GetConnectionAsync(cancellationToken);
            
            var properties = typeof(T).GetProperties();
            var columns = string.Join(", ", properties.Select(p => p.Name));
            var parameters = string.Join(", ", properties.Select((_, i) => $"@p{i}"));
            
            var sql = $"INSERT INTO {table} ({columns}) VALUES ({parameters})";

            await using var command = new NpgsqlCommand(sql, connection);
            
            for (int i = 0; i < properties.Length; i++)
            {
                var value = properties[i].GetValue(data) ?? DBNull.Value;
                command.Parameters.AddWithValue($"@p{i}", value);
            }

            var result = await command.ExecuteNonQueryAsync(cancellationToken);
            
            if (_options.EnableLogging)
            {
                _logger.LogDebug("Inserted {Rows} row(s) into {Table}", result, table);
            }

            return result > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inserting data into table {Table}", table);
            return false;
        }
    }

    public async Task<int> InsertBatchAsync<T>(string table, IEnumerable<T> data, CancellationToken cancellationToken = default) where T : class
    {
        var dataList = data.ToList();
        if (!dataList.Any())
            return 0;

        try
        {
            await using var connection = await GetConnectionAsync(cancellationToken);

            var properties = typeof(T).GetProperties();
            var columns = string.Join(", ", properties.Select(p => p.Name));
            var parameters = string.Join(", ", properties.Select((_, i) => $"@p{i}"));
            
            var sql = $"INSERT INTO {table} ({columns}) VALUES ({parameters})";

            var insertedCount = 0;
            var batchCount = 0;
            
            var transaction = await connection.BeginTransactionAsync(cancellationToken);
            
            try
            {
                await using var command = new NpgsqlCommand(sql, connection, transaction);
                
                foreach (var item in dataList)
                {
                    command.Parameters.Clear();
                    
                    for (int i = 0; i < properties.Length; i++)
                    {
                        var value = properties[i].GetValue(item) ?? DBNull.Value;
                        command.Parameters.AddWithValue($"@p{i}", value);
                    }

                    insertedCount += await command.ExecuteNonQueryAsync(cancellationToken);
                    batchCount++;

                    // Commit in batches to avoid memory issues
                    if (batchCount >= _options.BatchSize)
                    {
                        await transaction.CommitAsync(cancellationToken);
                        await transaction.DisposeAsync();
                        transaction = await connection.BeginTransactionAsync(cancellationToken);
                        command.Transaction = transaction;
                        batchCount = 0;
                    }
                }

                await transaction.CommitAsync(cancellationToken);
            }
            finally
            {
                await transaction.DisposeAsync();
            }
            
            if (_options.EnableLogging)
            {
                _logger.LogInformation("Inserted {Count} rows into {Table}", insertedCount, table);
            }

            return insertedCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error batch inserting data into table {Table}", table);
            return 0;
        }
    }

    public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            await using var connection = await GetConnectionAsync(cancellationToken);
            await using var command = new NpgsqlCommand(sql, connection);

            AddParameters(command, parameters);

            var results = new List<T>();
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                var item = MapToObject<T>(reader);
                results.Add(item);
            }

            if (_options.EnableLogging)
            {
                _logger.LogDebug("Query returned {Count} rows", results.Count);
            }

            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing query: {Sql}", sql);
            return Enumerable.Empty<T>();
        }
    }

    public async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            await using var connection = await GetConnectionAsync(cancellationToken);
            await using var command = new NpgsqlCommand(sql, connection);

            AddParameters(command, parameters);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return MapToObject<T>(reader);
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing query: {Sql}", sql);
            return null;
        }
    }

    public async Task<int> ExecuteAsync(string sql, object? parameters = null, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await GetConnectionAsync(cancellationToken);
            await using var command = new NpgsqlCommand(sql, connection);

            AddParameters(command, parameters);

            var result = await command.ExecuteNonQueryAsync(cancellationToken);
            
            if (_options.EnableLogging)
            {
                _logger.LogDebug("Command affected {Rows} row(s)", result);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing command: {Sql}", sql);
            return 0;
        }
    }

    public async Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await GetConnectionAsync(cancellationToken);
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

            if (property != null && !reader.IsDBNull(i))
            {
                var value = reader.GetValue(i);
                property.SetValue(obj, Convert.ChangeType(value, property.PropertyType));
            }
        }

        return obj;
    }

    public void Dispose()
    {
        if (_disposed) return;

        _logger.LogInformation("QuestDB repository disposed");
        _disposed = true;
    }
}
