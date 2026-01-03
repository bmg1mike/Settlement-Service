using PayHub.Reconciler.Application.Dtos;
using PayHub.Reconciler.Application.Services;
using PayHub.Reconciler.Domain.Interfaces;
using PayHub.Reconciler.Infrastructure;
using PayHub.Reconciler.Infrastructure.Messaging.Kafka;
using PayHub.Reconciler.TransferWorker;

var builder = Host.CreateApplicationBuilder(args);

// Register Infrastructure services (Database, Repositories, Kafka)
builder.Services.RegisterInfrastructureServices(builder.Configuration);

// Register Reconciliation Service
builder.Services.AddScoped<TransferReconciliationService>();

// Register Kafka Consumers for NIBSS and eTranzact
builder.Services.AddSingleton<IMessageConsumer<string, NibssTransactionDto>, KafkaConsumer<string, NibssTransactionDto>>();
builder.Services.AddSingleton<IMessageConsumer<string, ETranzactTransactionDto>, KafkaConsumer<string, ETranzactTransactionDto>>();

// Register the Worker
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
