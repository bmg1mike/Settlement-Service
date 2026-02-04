using PayHub.Reconciler.Application;
using PayHub.Reconciler.Infrastructure;
using PayHub.Reconciler.ETranzactWorker;
using Serilog;

var host = Host.CreateDefaultBuilder(args)
    .UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("WorkerType", "ETranzactReconciliation"))
    .ConfigureServices((hostContext, services) =>
    {
        // Register application and infrastructure services
        services.RegisterApplicationServices(hostContext.Configuration);
        services.RegisterInfrastructureServices(hostContext.Configuration);

        // Register the eTranzact reconciliation worker
        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();
