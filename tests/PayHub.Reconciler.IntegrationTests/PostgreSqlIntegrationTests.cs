using FluentAssertions;
using Testcontainers.PostgreSql;
using Xunit;
using Npgsql;

namespace PayHub.Reconciler.IntegrationTests.Infrastructure;

/// <summary>
/// Integration tests for PostgreSQL using Testcontainers
/// </summary>
public class PostgreSqlIntegrationTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgreSqlContainer = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("testdb")
        .WithUsername("testuser")
        .WithPassword("testpass")
        .WithCleanUp(true)
        .Build();

    [Fact]
    public async Task PostgreSQL_Container_Should_Start_Successfully()
    {
        // Arrange & Act - container started in InitializeAsync
        var connectionString = _postgreSqlContainer.GetConnectionString();

        // Assert
        connectionString.Should().NotBeNullOrEmpty();
        _postgreSqlContainer.State.Should().Be(DotNet.Testcontainers.Containers.TestcontainersStates.Running);
        await Task.CompletedTask;
    }

    [Fact]
    public async Task PostgreSQL_Should_Accept_Connections()
    {
        // Arrange
        await using var connection = new NpgsqlConnection(_postgreSqlContainer.GetConnectionString());

        // Act
        await connection.OpenAsync();

        // Assert
        connection.State.Should().Be(System.Data.ConnectionState.Open);
    }

    [Fact]
    public async Task PostgreSQL_Should_Execute_Queries()
    {
        // Arrange
        await using var connection = new NpgsqlConnection(_postgreSqlContainer.GetConnectionString());
        await connection.OpenAsync();

        // Act
        await using var command = new NpgsqlCommand("SELECT 1 + 1 AS result", connection);
        var result = await command.ExecuteScalarAsync();

        // Assert
        result.Should().Be(2);
    }

    [Fact]
    public async Task PostgreSQL_Should_Create_Table_And_Insert_Data()
    {
        // Arrange
        await using var connection = new NpgsqlConnection(_postgreSqlContainer.GetConnectionString());
        await connection.OpenAsync();

        // Act - Create table
        await using var createCommand = new NpgsqlCommand(
            "CREATE TABLE users (id SERIAL PRIMARY KEY, name VARCHAR(100), email VARCHAR(100))",
            connection);
        await createCommand.ExecuteNonQueryAsync();

        // Act - Insert data
        await using var insertCommand = new NpgsqlCommand(
            "INSERT INTO users (name, email) VALUES (@name, @email) RETURNING id",
            connection);
        insertCommand.Parameters.AddWithValue("name", "John Doe");
        insertCommand.Parameters.AddWithValue("email", "john@example.com");
        var userId = await insertCommand.ExecuteScalarAsync();

        // Assert
        userId.Should().NotBeNull();
        userId.Should().Be(1);

        // Verify data
        await using var selectCommand = new NpgsqlCommand("SELECT COUNT(*) FROM users", connection);
        var count = await selectCommand.ExecuteScalarAsync();
        count.Should().Be(1L);
    }

    public async Task InitializeAsync()
    {
        await _postgreSqlContainer.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _postgreSqlContainer.DisposeAsync();
    }
}
