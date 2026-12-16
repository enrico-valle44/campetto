
using System.Net;
using System.Net.Http.Json;

using Campetto.Api.Controllers;
using Campetto.IntegrationTests.Fixtures;

namespace Campetto.IntegrationTests.Info;

public sealed class InfoEndpointTests(CampettoApiFactory factory)
{
    [Fact]
    public async Task Get_info_returns_app_name_and_version()
    {
        // Arrange
        var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/api/info", TestContext.Current.CancellationToken);
        var body = await response.Content.ReadFromJsonAsync<AppInfoResponse>(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(body);
        Assert.Equal("campetto", body.Name);
        Assert.False(string.IsNullOrWhiteSpace(body.Version));
    }
}
