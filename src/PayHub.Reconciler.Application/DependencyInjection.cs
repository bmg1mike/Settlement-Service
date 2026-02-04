using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using PayHub.Reconciler.Application.Validators;
using PayHub.Reconciler.Application.Services;

namespace PayHub.Reconciler.Application;

public static class DependencyInjection
{
    public static IServiceCollection RegisterApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Register MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        // Register FluentValidation validators
        services.AddValidatorsFromAssembly(assembly);

        // Register ValidationBehavior as a pipeline behavior
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Register application services
        services.AddScoped<TransferReconciliationService>();
        services.AddScoped<ReversalService>();

        return services;
    }
}
