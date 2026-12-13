using EventPhotographer.Core.Features.Authorization;
using EventPhotographer.Core.Features.Authorization.PermissionRules;
using EventPhotographer.Core.Features.Users.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace EventPhotographer.App.Authorization;

internal sealed class PermissionsClaimTransformation(
    UserManager<User> userManager,
    IEnumerable<IPermissionRule> rules) 
    : IClaimsTransformation
{
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var user = await userManager.GetUserAsync(principal);
        if (user == null)
        {
            return principal;
        }

        var claimsIdentity = new ClaimsIdentity();

        var permissionClaims = rules.SelectMany(r => r.GetPermissions(user))
            .Distinct()
            .Select(p => new Claim(AccountClaims.Permission, p));

        claimsIdentity.AddClaims(permissionClaims);
        
        principal.AddIdentity(claimsIdentity);

        return principal;
    }
}
