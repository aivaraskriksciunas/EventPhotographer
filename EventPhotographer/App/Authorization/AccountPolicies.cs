using EventPhotographer.App.Events.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace EventPhotographer.App.Authorization;

internal static class AccountPolicies
{
    public const string ActiveParticipant = "ActiveParticipant";

    public static void Configure(AuthorizationOptions options)
    {
        options.AddPolicy(ActiveParticipant, policy => 
            policy.Requirements.Add(new IsActiveParticipantRequirement()));
    }
}
