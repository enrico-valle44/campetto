
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Campetto.Infrastructure.Email;

internal static class EmailRegistration
{
    public static IServiceCollection AddEmail(
        this IServiceCollection services, IConfiguration configuration, bool isOpenApiExport)
    {
        var emailOptionsBuilder = services.AddOptions<EmailOptions>()
            .Bind(configuration.GetSection("Email"))
            .ValidateDataAnnotations();
        if (!isOpenApiExport)
            emailOptionsBuilder.ValidateOnStart();
        services.AddTransient<IEmailService, SmtpEmailService>();
        return services;
    }
}
