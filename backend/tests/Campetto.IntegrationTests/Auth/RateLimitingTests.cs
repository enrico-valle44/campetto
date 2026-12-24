using System.Net;
using System.Net.Http.Json;

using Campetto.Api.Contracts.Auth;
using Campetto.IntegrationTests.Fixtures;

using static Campetto.IntegrationTests.Auth.AuthTestHelpers;

namespace Campetto.IntegrationTests.Auth;

public class RateLimitingTests(CampettoApiFactory factory)
{
    [Fact]
    public async Task Auth_requests_over_the_limit_return_429()
    {
        await using var limitedFactory = factory.WithWebHostBuilder(
            builder => builder.UseSetting("RateLimiting:AuthRequestsPerMinute", "3"));
        using var client = limitedFactory.CreateClient();

        var request = new LoginRequest(NewRequest().Email, "password sbagliata");

        for (var attempt = 0; attempt < 3; attempt++)
        {
            var allowed = await client.PostAsJsonAsync(
                "/api/auth/login", request, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.Unauthorized, allowed.StatusCode);
        }

        var rejected = await client.PostAsJsonAsync(
            "/api/auth/login", request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
    }
}
