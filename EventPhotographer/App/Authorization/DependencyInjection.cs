using Microsoft.AspNetCore.Authentication;

namespace EventPhotographer.App.Authorization;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthorizationModule(this IServiceCollection services)
    {
        // Register claim transformation for authentication
        services.AddTransient<IClaimsTransformation, PermissionsClaimTransformation>();

        return services;
    }
}
