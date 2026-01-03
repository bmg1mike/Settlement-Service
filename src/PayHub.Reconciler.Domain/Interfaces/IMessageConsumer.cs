namespace PayHub.Reconciler.Domain.Interfaces;

/// <summary>
/// Interface for message consumer (e.g., Kafka)
/// </summary>
/// <typeparam name="TKey">Type of the message key</typeparam>
/// <typeparam name="TValue">Type of the message value</typeparam>
public interface IMessageConsumer<TKey, TValue>
{
    /// <summary>
    /// Subscribes to the specified topics
    /// </summary>
    void Subscribe(IEnumerable<string> topics);

    /// <summary>
    /// Starts consuming messages
    /// </summary>
    Task StartAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops consuming messages
    /// </summary>
    Task StopAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Event fired when a message is received
    /// </summary>
    event Func<TKey, TValue, IDictionary<string, string>, Task> OnMessageReceived;
}
