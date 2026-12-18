using Campetto.Infrastructure.Email;
using Campetto.Infrastructure.Identity;
using Campetto.Infrastructure.Persistence;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Campetto.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
       this IServiceCollection services, IConfiguration configuration, bool isOpenApiExport)
    {
        return services
            .AddPersistence(configuration, isOpenApiExport)
            .AddIdentityServices()
            .AddDataProtectionKeys(isOpenApiExport)
            .AddEmail(configuration, isOpenApiExport);
    }
}
