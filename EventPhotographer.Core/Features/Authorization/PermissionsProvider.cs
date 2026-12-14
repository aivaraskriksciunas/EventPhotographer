using EventPhotographer.Core.Features.Authorization.PermissionRules;
using EventPhotographer.Core.Features.Users.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventPhotographer.Core.Features.Authorization;

public class PermissionsProvider(
    IEnumerable<IPermissionRule> rules)
{
    public async Task<IEnumerable<string>> GetUserPermissionsAsync(User user)
    {
        return rules
            .SelectMany(r => r.GetPermissions(user))
            .Distinct();
    }
}
