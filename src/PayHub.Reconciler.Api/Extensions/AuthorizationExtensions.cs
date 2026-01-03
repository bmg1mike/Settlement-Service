using PayHub.Reconciler.Api.Auth;

namespace PayHub.Reconciler.Api.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddCustomAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            // Add custom policies
            options.AddCustomPolicies();

            // Require authenticated users by default
            options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            // Additional custom policies
            options.AddPolicy("RequireAdminRole", policy =>
                policy.RequireRole("Admin"));

            options.AddPolicy("RequireManagerRole", policy =>
                policy.RequireRole("Manager", "Admin"));

            options.AddPolicy("RequireApiScope", policy =>
                policy.RequireClaim("scope", "api.read", "api.write"));
        });

        return services;
    }
}
