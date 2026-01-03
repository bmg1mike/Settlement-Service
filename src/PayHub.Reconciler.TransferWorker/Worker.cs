using PayHub.Reconciler.Application.Dtos;
using PayHub.Reconciler.Application.Services;
using PayHub.Reconciler.Domain.Interfaces;

namespace PayHub.Reconciler.TransferWorker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IMessageConsumer<string, NibssTransactionDto> _nibssConsumer;
    private readonly IMessageConsumer<string, ETranzactTransactionDto> _etranzactConsumer;
    private readonly IServiceProvider _serviceProvider;

    public Worker(
        ILogger<Worker> logger,
        IMessageConsumer<string, NibssTransactionDto> nibssConsumer,
        IMessageConsumer<string, ETranzactTransactionDto> etranzactConsumer,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _nibssConsumer = nibssConsumer;
        _etranzactConsumer = etranzactConsumer;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Transfer Reconciliation Worker starting at: {Time}", DateTimeOffset.UtcNow);

        // Subscribe to Kafka topics
        _nibssConsumer.Subscribe(new[] { "nibss-transactions" });
        _etranzactConsumer.Subscribe(new[] { "etranzact-transactions" });

        // Register message handlers
        _nibssConsumer.OnMessageReceived += HandleNibssTransactionAsync;
        _etranzactConsumer.OnMessageReceived += HandleETranzactTransactionAsync;

        // Start consuming
        var nibssTask = _nibssConsumer.StartAsync(stoppingToken);
        var etranzactTask = _etranzactConsumer.StartAsync(stoppingToken);

        _logger.LogInformation("Transfer Reconciliation Worker started - listening to Kafka topics");

        await Task.WhenAll(nibssTask, etranzactTask);

        _logger.LogInformation("Transfer Reconciliation Worker stopping at: {Time}", DateTimeOffset.UtcNow);
    }

    private async Task HandleNibssTransactionAsync(
        string key,
        NibssTransactionDto transaction,
        IDictionary<string, string> headers)
    {
        try
        {
            _logger.LogInformation(
                "Received NIBSS transaction: SessionId={SessionId}, Amount={Amount}",
                transaction.SessionId,
                transaction.Amount);

            // Create a scope for the reconciliation service
            using var scope = _serviceProvider.CreateScope();
            var reconciliationService = scope.ServiceProvider.GetRequiredService<TransferReconciliationService>();

            await reconciliationService.ReconcileNibssTransactionAsync(transaction);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error handling NIBSS transaction: SessionId={SessionId}",
                transaction.SessionId);
        }
    }

    private async Task HandleETranzactTransactionAsync(
        string key,
        ETranzactTransactionDto transaction,
        IDictionary<string, string> headers)
    {
        try
        {
            _logger.LogInformation(
                "Received eTranzact transaction: Reference={Reference}, Amount={Amount}",
                transaction.EtranzactReference,
                transaction.TransAmount);

            // Create a scope for the reconciliation service
            using var scope = _serviceProvider.CreateScope();
            var reconciliationService = scope.ServiceProvider.GetRequiredService<TransferReconciliationService>();

            await reconciliationService.ReconcileETranzactTransactionAsync(transaction);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error handling eTranzact transaction: Reference={Reference}",
                transaction.EtranzactReference);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Transfer Reconciliation Worker is stopping");

        await _nibssConsumer.StopAsync(cancellationToken);
        await _etranzactConsumer.StopAsync(cancellationToken);

        await base.StopAsync(cancellationToken);
    }
}
