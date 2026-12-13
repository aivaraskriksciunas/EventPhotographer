using EventPhotographer.App.Authorization;
using EventPhotographer.App.Content;
using EventPhotographer.App.Events;
using EventPhotographer.App.MessagingIntegrations;
using EventPhotographer.App.Users;
using EventPhotographer.Core.Configuration;
using EventPhotographer.Core.Exceptions;
using EventPhotographer.Core.Features.Users.Entities;
using EventPhotographer.Core.Middleware;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;

namespace EventPhotographer.Core;

public static class Setup
{
    public static IServiceCollection AddAppModules(this IServiceCollection services)
    {
        services.AddEventsModule();
        services.AddUsersModule();
        services.AddAuthorizationModule();
        services.AddContentModule();
        services.AddMessagingIntegrationsModule();

        // Load FluentValidation validators from this assembly
        services.AddValidatorsFromAssemblyContaining<Program>(ServiceLifetime.Scoped, includeInternalTypes: true);

        services.AddScoped<ParticipantMiddleware>();

        return services;
    }

    public static IServiceCollection AddAppExceptionHandlers(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<ValidationExceptionHandler>();

        return services;
    }

    public static IServiceCollection AddAppAuth(this IServiceCollection services)
    {
        services.AddIdentity<User, IdentityRole>(
            options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 8;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.HttpOnly = true;
            options.SlidingExpiration = true;
            options.ExpireTimeSpan = TimeSpan.FromDays(30);
            options.Cookie.Name = "AuthenticationCookie";
            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };
        });

        services.AddDataProtection()
            .PersistKeysToDbContext<AppDbContext>()
            .SetApplicationName("EventPhotographer");

        services.AddAuthorization(AccountPolicies.Configure);
        services.AddTransient<IAuthorizationPolicyProvider, AppAuthorizationPolicyProvider>();

        return services;
    }

    public static IServiceCollection AddConfiguration(this IServiceCollection services, ConfigurationManager configuration)
    {
        services.Configure<ShareableLinkOptions>(configuration.GetSection("ShareableLink"));
        services.Configure<ObjectStorageConfiguration>(configuration.GetSection("ObjectStorage"));
        services.Configure<WhatsAppConfiguration>(configuration.GetSection("WhatsApp"));

        return services;
    }

    public static IServiceCollection AddWorkerConsumers(this IServiceCollection services)
    {
        services.AddScoped<Consumers.UploadedFileNotificationConsumer>();
    
        return services;
    }


    public static WebApplication UseApplicationMiddleware(this WebApplication app)
    {
        app.UseMiddleware<ParticipantMiddleware>();

        return app;
    }

    public static WebApplication MapAppSignalRHubs(this WebApplication app)
    {
        app.MapHub<Hubs.UploadNotificationHub>("/hubs/upload-notifications");

        return app;
    }
}
