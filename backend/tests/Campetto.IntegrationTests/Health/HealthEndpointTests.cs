
using System.Net;
using Campetto.IntegrationTests.Fixtures;

namespace Campetto.IntegrationTests.Health;

public sealed class HealthEndpointTests(CampettoApiFactory factory)
{
    [Fact]
    public async Task Get_health_returns_healthy()
    {
        // Arrange
        var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", body);
    }
}
