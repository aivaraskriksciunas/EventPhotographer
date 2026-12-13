using EventPhotographer.Core.Features.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace EventPhotographer.App.Authorization;

public class AppAuthorizationPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public AppAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options) : base(options) {}

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        // Check if the policy name starts with the "Permissions." prefix
        if (policyName.StartsWith(Permissions.ClaimPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var policy = new AuthorizationPolicyBuilder()
                .RequireClaim(AccountClaims.Permission, policyName)
                .Build();

            return await Task.FromResult(policy);
        }

        // Fallback
        return await base.GetPolicyAsync(policyName);
    }

}
