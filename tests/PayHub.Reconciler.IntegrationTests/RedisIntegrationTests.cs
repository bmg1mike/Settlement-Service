using FluentAssertions;
using StackExchange.Redis;
using Testcontainers.Redis;
using Xunit;

namespace PayHub.Reconciler.IntegrationTests.Infrastructure;

/// <summary>
/// Integration tests for Redis/Valkey using Testcontainers
/// </summary>
public class RedisIntegrationTests : IAsyncLifetime
{
    private readonly RedisContainer _redisContainer = new RedisBuilder()
        .WithImage("redis:7-alpine")
        .WithCleanUp(true)
        .Build();

    private IConnectionMultiplexer? _redis;

    [Fact]
    public async Task Redis_Container_Should_Start_Successfully()
    {
        // Arrange & Act - container started in InitializeAsync
        var connectionString = _redisContainer.GetConnectionString();
        await Task.CompletedTask;

        // Assert
        connectionString.Should().NotBeNullOrEmpty();
        _redisContainer.State.Should().Be(DotNet.Testcontainers.Containers.TestcontainersStates.Running);
    }

    [Fact]
    public async Task Redis_Should_Accept_Connections()
    {
        // Arrange & Act
        _redis!.IsConnected.Should().BeTrue();
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Redis_Should_Set_And_Get_Values()
    {
        // Arrange
        var db = _redis!.GetDatabase();
        var key = "test:key";
        var value = "test-value";

        // Act
        await db.StringSetAsync(key, value);
        var result = await db.StringGetAsync(key);

        // Assert
        result.ToString().Should().Be(value);
    }

    [Fact]
    public async Task Redis_Should_Support_Expiration()
    {
        // Arrange
        var db = _redis!.GetDatabase();
        var key = "test:expiring";
        var value = "will-expire";

        // Act
        await db.StringSetAsync(key, value, TimeSpan.FromSeconds(1));
        var exists = await db.KeyExistsAsync(key);
        
        // Wait for expiration
        await Task.Delay(1100);
        var existsAfterExpiry = await db.KeyExistsAsync(key);

        // Assert
        exists.Should().BeTrue();
        existsAfterExpiry.Should().BeFalse();
    }

    [Fact]
    public async Task Redis_Should_Support_Hash_Operations()
    {
        // Arrange
        var db = _redis!.GetDatabase();
        var hashKey = "test:hash";

        // Act
        await db.HashSetAsync(hashKey, new HashEntry[]
        {
            new HashEntry("field1", "value1"),
            new HashEntry("field2", "value2")
        });

        var field1 = await db.HashGetAsync(hashKey, "field1");
        var field2 = await db.HashGetAsync(hashKey, "field2");
        var allFields = await db.HashGetAllAsync(hashKey);

        // Assert
        field1.ToString().Should().Be("value1");
        field2.ToString().Should().Be("value2");
        allFields.Length.Should().Be(2);
    }

    [Fact]
    public async Task Redis_Should_Support_List_Operations()
    {
        // Arrange
        var db = _redis!.GetDatabase();
        var listKey = "test:list";

        // Act
        await db.ListRightPushAsync(listKey, "item1");
        await db.ListRightPushAsync(listKey, "item2");
        await db.ListRightPushAsync(listKey, "item3");

        var length = await db.ListLengthAsync(listKey);
        var items = await db.ListRangeAsync(listKey);

        // Assert
        length.Should().Be(3);
        items.Should().HaveCount(3);
        items[0].ToString().Should().Be("item1");
    }

    [Fact]
    public async Task Redis_Should_Support_Pub_Sub()
    {
        // Arrange
        var subscriber = _redis!.GetSubscriber();
        var channel = RedisChannel.Literal("test:channel");
        var receivedMessage = string.Empty;
        var messageReceived = new TaskCompletionSource<bool>();

        // Act
        await subscriber.SubscribeAsync(channel, (ch, message) =>
        {
            receivedMessage = message!;
            messageReceived.SetResult(true);
        });

        await subscriber.PublishAsync(RedisChannel.Literal("test:channel"), "Hello from Testcontainers!");
        await messageReceived.Task.WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        receivedMessage.Should().Be("Hello from Testcontainers!");
    }

    public async Task InitializeAsync()
    {
        await _redisContainer.StartAsync();
        _redis = await ConnectionMultiplexer.ConnectAsync(_redisContainer.GetConnectionString());
    }

    public async Task DisposeAsync()
    {
        _redis?.Dispose();
        await _redisContainer.DisposeAsync();
    }
}
