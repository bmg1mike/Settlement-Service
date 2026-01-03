using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace PayHub.Reconciler.Api.Extensions;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddCustomRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.AddTokenBucketLimiter("api", config =>
            {
                config.TokenLimit = 100;
                config.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                config.QueueLimit = 5;
                config.ReplenishmentPeriod = TimeSpan.FromSeconds(10);
                config.TokensPerPeriod = 20;
                config.AutoReplenishment = true;
            });

            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.HttpContext.Response.WriteAsync("Too many requests", token);
            };
        });

        return services;
    }
}
