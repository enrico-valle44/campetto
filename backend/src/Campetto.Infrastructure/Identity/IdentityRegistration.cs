using Campetto.Domain.Entities;
using Campetto.Infrastructure.Persistence;

using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Campetto.Infrastructure.Identity;

internal static class IdentityRegistration
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services)
    {
        services.AddIdentityCore<User>(options =>
        {
            options.Password.RequiredLength = User.PasswordMinLength;
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            // The user name is the email: its format is checked by the request validators.
            options.User.AllowedUserNameCharacters = string.Empty;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
        })
            .AddEntityFrameworkStores<CampettoDbContext>()
            .AddDefaultTokenProviders();

        services.Configure<PasswordHasherOptions>(options => options.IterationCount = 210_000);

        return services;
    }

    public static IServiceCollection AddDataProtectionKeys(
        this IServiceCollection services, bool isOpenApiExport)
    {
        var dataProtection = services.AddDataProtection().SetApplicationName("campetto");

        if (!isOpenApiExport)
            dataProtection.PersistKeysToDbContext<CampettoDbContext>();

        return services;
    }
}
