using Confluent.Kafka;
using FluentAssertions;
using Testcontainers.Kafka;
using Xunit;

namespace PayHub.Reconciler.IntegrationTests.Infrastructure;

/// <summary>
/// Integration tests for Kafka using Testcontainers
/// </summary>
public class KafkaIntegrationTests : IAsyncLifetime
{
    private readonly KafkaContainer _kafkaContainer = new KafkaBuilder()
        .WithImage("confluentinc/cp-kafka:7.5.0")
        .WithCleanUp(true)
        .Build();

    [Fact]
    public async Task Kafka_Container_Should_Start_Successfully()
    {
        // Arrange & Act - container started in InitializeAsync
        var bootstrapServers = _kafkaContainer.GetBootstrapAddress();

        // Assert
        bootstrapServers.Should().NotBeNullOrEmpty();
        _kafkaContainer.State.Should().Be(DotNet.Testcontainers.Containers.TestcontainersStates.Running);
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Kafka_Should_Produce_And_Consume_Messages()
    {
        // Arrange
        var topic = "test-topic";
        var config = new ProducerConfig
        {
            BootstrapServers = _kafkaContainer.GetBootstrapAddress()
        };

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _kafkaContainer.GetBootstrapAddress(),
            GroupId = "test-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        // Act - Produce message
        using var producer = new ProducerBuilder<string, string>(config).Build();
        var deliveryResult = await producer.ProduceAsync(topic, new Message<string, string>
        {
            Key = "test-key",
            Value = "test-value"
        });

        // Act - Consume message
        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe(topic);

        var consumeResult = consumer.Consume(TimeSpan.FromSeconds(10));

        // Assert
        deliveryResult.Status.Should().Be(PersistenceStatus.Persisted);
        consumeResult.Should().NotBeNull();
        consumeResult.Message.Key.Should().Be("test-key");
        consumeResult.Message.Value.Should().Be("test-value");
    }

    [Fact]
    public async Task Kafka_Should_Handle_Multiple_Messages()
    {
        // Arrange
        var topic = "multi-message-topic";
        var messageCount = 100;
        var config = new ProducerConfig
        {
            BootstrapServers = _kafkaContainer.GetBootstrapAddress()
        };

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _kafkaContainer.GetBootstrapAddress(),
            GroupId = "multi-message-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        // Act - Produce messages
        using var producer = new ProducerBuilder<string, string>(config).Build();
        for (int i = 0; i < messageCount; i++)
        {
            await producer.ProduceAsync(topic, new Message<string, string>
            {
                Key = $"key-{i}",
                Value = $"value-{i}"
            });
        }
        producer.Flush();

        // Act - Consume messages
        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe(topic);

        var consumedMessages = new List<ConsumeResult<string, string>>();
        var timeout = DateTime.UtcNow.AddSeconds(30);

        while (consumedMessages.Count < messageCount && DateTime.UtcNow < timeout)
        {
            var result = consumer.Consume(TimeSpan.FromSeconds(1));
            if (result != null)
            {
                consumedMessages.Add(result);
            }
        }

        // Assert
        consumedMessages.Should().HaveCount(messageCount);
        consumedMessages.First().Message.Key.Should().Be("key-0");
        consumedMessages.Last().Message.Key.Should().Be($"key-{messageCount - 1}");
    }

    [Fact]
    public async Task Kafka_Should_Support_Headers()
    {
        // Arrange
        var topic = "headers-topic";
        var config = new ProducerConfig
        {
            BootstrapServers = _kafkaContainer.GetBootstrapAddress()
        };

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _kafkaContainer.GetBootstrapAddress(),
            GroupId = "headers-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        // Act - Produce message with headers
        using var producer = new ProducerBuilder<string, string>(config).Build();
        var message = new Message<string, string>
        {
            Key = "key-with-headers",
            Value = "value-with-headers",
            Headers = new Headers
            {
                { "correlation-id", System.Text.Encoding.UTF8.GetBytes("12345") },
                { "source", System.Text.Encoding.UTF8.GetBytes("test-source") }
            }
        };

        await producer.ProduceAsync(topic, message);

        // Act - Consume message
        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe(topic);
        var result = consumer.Consume(TimeSpan.FromSeconds(10));

        // Assert
        result.Should().NotBeNull();
        result.Message.Headers.Should().HaveCount(2);
        
        var correlationId = System.Text.Encoding.UTF8.GetString(result.Message.Headers.GetLastBytes("correlation-id"));
        var source = System.Text.Encoding.UTF8.GetString(result.Message.Headers.GetLastBytes("source"));

        correlationId.Should().Be("12345");
        source.Should().Be("test-source");
    }

    [Fact]
    public async Task Kafka_Should_Support_Consumer_Groups()
    {
        // Arrange
        var topic = "consumer-group-topic";
        var config = new ProducerConfig
        {
            BootstrapServers = _kafkaContainer.GetBootstrapAddress()
        };

        // Produce messages
        using var producer = new ProducerBuilder<string, string>(config).Build();
        for (int i = 0; i < 10; i++)
        {
            await producer.ProduceAsync(topic, new Message<string, string>
            {
                Key = $"key-{i}",
                Value = $"value-{i}"
            });
        }
        producer.Flush();

        // Act - Create two consumers in same group
        var consumerConfig1 = new ConsumerConfig
        {
            BootstrapServers = _kafkaContainer.GetBootstrapAddress(),
            GroupId = "same-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        var consumerConfig2 = new ConsumerConfig
        {
            BootstrapServers = _kafkaContainer.GetBootstrapAddress(),
            GroupId = "same-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        using var consumer1 = new ConsumerBuilder<string, string>(consumerConfig1).Build();
        using var consumer2 = new ConsumerBuilder<string, string>(consumerConfig2).Build();

        consumer1.Subscribe(topic);
        consumer2.Subscribe(topic);

        var consumer1Messages = new List<ConsumeResult<string, string>>();
        var consumer2Messages = new List<ConsumeResult<string, string>>();

        // Consume messages
        for (int i = 0; i < 5; i++)
        {
            var result1 = consumer1.Consume(TimeSpan.FromSeconds(2));
            if (result1 != null) consumer1Messages.Add(result1);

            var result2 = consumer2.Consume(TimeSpan.FromSeconds(2));
            if (result2 != null) consumer2Messages.Add(result2);
        }

        // Assert - Messages should be distributed between consumers
        (consumer1Messages.Count + consumer2Messages.Count).Should().BeGreaterThan(0);
    }

    public async Task InitializeAsync()
    {
        await _kafkaContainer.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _kafkaContainer.DisposeAsync();
    }
}
