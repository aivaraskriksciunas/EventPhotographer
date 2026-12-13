using EventPhotographer.Core.Features.Users.Entities;

namespace EventPhotographer.Core.Features.Authorization.PermissionRules;

public class ValidatedAccountPermissionRule : IPermissionRule
{
    public IEnumerable<string> GetPermissions(User user)
    {
        if (!user.EmailConfirmed)
        {
            return [];
        }

        return [Permissions.Events.Create];
    }
}
