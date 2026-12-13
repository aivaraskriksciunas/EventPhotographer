using Microsoft.AspNetCore.Authorization;

namespace EventPhotographer.App.Authorization.Attributes;

internal class ActiveParticipantRequiredAttribute : AuthorizeAttribute
{
    public ActiveParticipantRequiredAttribute()
    {
        Policy = AccountPolicies.ActiveParticipant;
    }
}
