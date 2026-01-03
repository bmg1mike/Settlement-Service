namespace PayHub.Reconciler.Domain.Interfaces;

/// <summary>
/// Interface for message producer (e.g., Kafka)
/// </summary>
/// <typeparam name="TKey">Type of the message key</typeparam>
/// <typeparam name="TValue">Type of the message value</typeparam>
public interface IMessageProducer<TKey, TValue>
{
    /// <summary>
    /// Produces a message to the specified topic
    /// </summary>
    Task<bool> ProduceAsync(string topic, TKey key, TValue value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Produces a message to the specified topic with headers
    /// </summary>
    Task<bool> ProduceAsync(string topic, TKey key, TValue value, IDictionary<string, string>? headers, CancellationToken cancellationToken = default);

    /// <summary>
    /// Produces a batch of messages to the specified topic
    /// </summary>
    Task<int> ProduceBatchAsync(string topic, IEnumerable<(TKey Key, TValue Value)> messages, CancellationToken cancellationToken = default);
}
