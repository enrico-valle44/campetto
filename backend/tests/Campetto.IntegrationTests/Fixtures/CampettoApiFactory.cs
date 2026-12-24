using Campetto.Infrastructure.Email;
using Campetto.Infrastructure.Persistence;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Testcontainers.PostgreSql;

namespace Campetto.IntegrationTests.Fixtures;

public sealed class CampettoApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18-alpine").Build();
    public FakeEmailService Emails { get; } = new();

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync();
        var options = new DbContextOptionsBuilder<CampettoDbContext>()
            .UseNpgsql(_postgres.GetConnectionString()).Options;

        await using var db = new CampettoDbContext(options);
        await db.Database.MigrateAsync();

        _ = Server;
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("IntegrationTests");
        builder.UseSetting("ConnectionStrings:Default", _postgres.GetConnectionString());
        builder.UseSetting("Email:Host", "localhost");
        builder.UseSetting("Email:Port", "1025");
        builder.UseSetting("Email:FromAddress", "no-reply@campetto.test");
        builder.UseSetting("Email:FromName", "campetto");
        builder.UseSetting("Frontend:BaseUrl", "https://campetto.test");
        builder.UseSetting("Jwt:SigningKey", "integration-tests-signing-key-not-secret");
        builder.UseSetting("RateLimiting:AuthRequestsPerMinute", "1000");
        builder.ConfigureTestServices(services => services.AddSingleton<IEmailService>(Emails));
    }
}
