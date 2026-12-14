using EventPhotographer.Core.Features.Authorization.PermissionRules;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventPhotographer.Core.Features.Authorization;

internal static class DependencyInjection
{
    public static void AddAuthorizationServices(this IServiceCollection services)
    {
        services.AddScoped<IPermissionRule, ValidatedAccountPermissionRule>();
        services.AddScoped<PermissionsProvider>();
    }
}
