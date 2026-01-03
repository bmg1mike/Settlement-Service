using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace PayHub.Reconciler.Api.Auth;

public static class AuthorizationPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string UserManager = "UserManager";
    public const string ServiceAccount = "ServiceAccount";

    public static void AddCustomPolicies(this AuthorizationOptions options)
    {
        // Admin Only Policy - requires Admin role
        options.AddPolicy(AdminOnly, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim(ClaimTypes.Role, "Admin");
        });

        // User Manager Policy - requires Manager or Admin role
        options.AddPolicy(UserManager, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireAssertion(context =>
                context.User.HasClaim(c =>
                    c.Type == ClaimTypes.Role &&
                    (c.Value == "Manager" || c.Value == "Admin")));
        });

        // Service Account Policy - requires specific service account claim
        options.AddPolicy(ServiceAccount, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("account_type", "service");
        });
    }
}
