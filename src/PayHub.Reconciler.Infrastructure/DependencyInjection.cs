using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using PayHub.Reconciler.Infrastructure.Persistence;
using PayHub.Reconciler.Infrastructure.Repositories;
using PayHub.Reconciler.Infrastructure.Services;
using PayHub.Reconciler.Infrastructure.Services.Reconciliation;
using PayHub.Reconciler.Infrastructure.Caching;
using PayHub.Reconciler.Domain.Interfaces;
using PayHub.Reconciler.Infrastructure.Configuration;
using PayHub.Reconciler.Infrastructure.TimeSeries;
using PayHub.Reconciler.Application.Interfaces;
using PayHub.Reconciler.Infrastructure.Messaging.Kafka;
using PayHub.Reconciler.Infrastructure.Health;

namespace PayHub.Reconciler.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection RegisterInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configure database context
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var databaseProvider = configuration.GetValue<string>("PostgreSQL") ?? "InMemory";

        switch (databaseProvider.ToLowerInvariant())
        {
            case "postgres":
            case "postgresql":
                services.AddDbContext<AppDbContext>(options =>
                    options.UseNpgsql(connectionString, npgsqlOptions =>
                    {
                        npgsqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorCodesToAdd: null);
                        npgsqlOptions.CommandTimeout(30);
                    }));
                break;
            case "sqlserver":
            case "mssql":
                services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(connectionString, sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorNumbersToAdd: null);
                    }));
                break;
            default:
                // Use in-memory database for development/testing
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase("PayHub_Reconciler_Db"));
                break;
        }

        // Register repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IFileProcessingRepository, FileProcessingRepository>();
        services.AddScoped<IReconciliationRepository, ReconciliationRepository>();
        services.AddScoped<IPayHubTransactionRepository, PayHubTransactionRepository>();
        services.AddScoped<IReconciliationSessionRepository, ReconciliationSessionRepository>();
        services.AddScoped<IReversalRequestRepository, ReversalRequestRepository>();
        services.AddScoped<IReconciliationExceptionRepository, ReconciliationExceptionRepository>();

        // Register NIBSS File Parser
        services.AddScoped<NibssFileParser>();

        // Register eTranzact File Parser
        services.AddScoped<ETranzactFileParser>();

        // Register File Processor Service
        services.AddScoped<IFileProcessorService, FileProcessorService>();

        // Register provider-specific reconciliation services
        services.AddScoped<INibssReconciliationService, NibssReconciliationService>();
        services.AddScoped<IETranzactReconciliationService, ETranzactReconciliationService>();

        // Register reconciliation orchestrator
        services.AddScoped<PerSessionReconciliationService>();

        // Register mappers
        services.AddScoped<NibssSettlementMapper>();
        services.AddScoped<IncomingTransferMapper>();

        // Register Caching Service
        services.Configure<ValkeyOptions>(configuration.GetSection("Valkey"));
        services.AddSingleton<ICacheService, ValkeyService>();

        // Register Time Series Services
        services.Configure<QuestDBOptions>(configuration.GetSection("QuestDB"));
        services.AddScoped<ITimeSeriesRepository, QuestDBRepository>();
        services.AddScoped<IQuestDBService, QuestDBService>();

        // Register Kafka Messaging Services
        services.Configure<KafkaOptions>(configuration.GetSection("Kafka"));
        services.AddSingleton(typeof(IMessageProducer<,>), typeof(KafkaProducer<,>));
        // Note: Kafka consumers are registered as hosted services in the API/Worker layer

        // Register health checks for infrastructure services
        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>("database", HealthStatus.Degraded, tags: new[] { "db", "ready" })
            .AddCheck<KafkaHealthCheck>("kafka", HealthStatus.Degraded, tags: new[] { "kafka", "messaging", "ready" })
            ;

        return services;
    }
}
