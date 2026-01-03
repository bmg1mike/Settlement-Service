using PayHub.Reconciler.Application;
using PayHub.Reconciler.Infrastructure;
using PayHub.Reconciler.MainWorker;
using PayHub.Reconciler.Infrastructure.Configuration;
using Serilog;

var host = Host.CreateDefaultBuilder(args)
    .UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext())
    .ConfigureServices((hostContext, services) =>
    {
        // Register configuration
        services.Configure<FileWatcherOptions>(hostContext.Configuration.GetSection(FileWatcherOptions.SectionName));

        // Register application and infrastructure services
        services.RegisterApplicationServices(hostContext.Configuration);
        services.RegisterInfrastructureServices(hostContext.Configuration);

        // Register the file watcher worker
        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();
