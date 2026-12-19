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

        if (!isOpenApiExport)
            frontendOptionsBuilder.ValidateOnStart();

        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
        services.AddScoped<AuthService>();

        return services;
    }
}
