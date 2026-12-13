namespace EventPhotographer.Core.Features.Authorization;

public static class Permissions
{
    public const string ClaimPrefix = "Permissions.";

    public static class Events
    {
        public const string Create = ClaimPrefix + "Events.Create";
    }
}
