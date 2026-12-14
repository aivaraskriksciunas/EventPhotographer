using EventPhotographer.Core.Features.Authorization;
using EventPhotographer.Core.Features.Authorization.PermissionRules;
using EventPhotographer.Core.Features.Users.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace EventPhotographer.App.Authorization;

internal sealed class PermissionsClaimTransformation(
    UserManager<User> userManager,
    PermissionsProvider permissionsProvider) 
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

        var permissionClaims = (await permissionsProvider.GetUserPermissionsAsync(user))
            .Select(p => new Claim(AccountClaims.Permission, p));

        claimsIdentity.AddClaims(permissionClaims);
        
        principal.AddIdentity(claimsIdentity);

        return principal;
    }
}
