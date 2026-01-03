using PayHub.Reconciler.Api.Endpoints;

namespace PayHub.Reconciler.Api.Configuration;

public static class EndpointConfiguration
{
    public static IApplicationBuilder ConfigureEndpoints(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        var endpoints = app as IEndpointRouteBuilder ??
            throw new InvalidOperationException($"The {nameof(app)} doesn't contain {nameof(IEndpointRouteBuilder)}");

        endpoints.MapUserEndpoints();
        endpoints.MapHealthChecks("/health");
        return app;
    }
}
