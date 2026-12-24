using System.Threading.RateLimiting;

using Campetto.Api.Options;

using Microsoft.Extensions.Options;

namespace Campetto.Api;

internal static class RateLimitingRegistration
{
    public const string AuthPolicy = "auth";

    public static IServiceCollection AddRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            limiter.AddPolicy(AuthPolicy, httpContext =>
            {
                var options = httpContext.RequestServices.GetRequiredService<IOptions<RateLimitOptions>>().Value;
                var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(clientIp, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = options.AuthRequestsPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                });
            });
        });

        return services;
    }
}
