using EventPhotographer.Core.Features.Users.Entities;

namespace EventPhotographer.Core.Features.Authorization.PermissionRules;

public interface IPermissionRule
{
    public IEnumerable<string> GetPermissions(User user);
}