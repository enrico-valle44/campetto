using Campetto.Api.Options;
using Campetto.Api.Services;
using Campetto.Api.Validators.Auth;

using FluentValidation;

namespace Campetto.Api;

internal static class ApiRegistration
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services, IConfiguration configuration, bool isOpenApiExport)
    {
        var frontendOptionsBuilder = services.AddOptions<FrontendOptions>()
            .Bind(configuration.GetSection("Frontend"))
            .ValidateDataAnnotations();

        var jwtOptionsBuilder = services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection("Jwt"))
            .ValidateDataAnnotations();

        if (!isOpenApiExport)
        {
            frontendOptionsBuilder.ValidateOnStart();
            jwtOptionsBuilder.ValidateOnStart();
        }

        ValidatorOptions.Global.LanguageManager.Enabled = false;
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
        services.AddScoped<AuthService>();
        services.AddSingleton<AccessTokenService>();
        services.AddJwtAuthentication();
        services.AddScoped<UserService>();

        return services;
    }
}
