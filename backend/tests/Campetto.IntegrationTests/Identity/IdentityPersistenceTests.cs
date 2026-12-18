
using Campetto.Domain.Entities;
using Campetto.Infrastructure.Persistence;
using Campetto.IntegrationTests.Fixtures;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Npgsql;

namespace Campetto.IntegrationTests.Identity;

public class IdentityPersistenceTests(CampettoApiFactory factory)
{
    [Fact]
    public async Task CreateAsync_stores_hashed_password()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var db = scope.ServiceProvider.GetRequiredService<CampettoDbContext>();

        const string password = "correct horse battery";
        var email = UniqueEmail();

        var result = await userManager.CreateAsync(NewUser(email), password);

        Assert.True(result.Succeeded, string.Join(", ", result.Errors.Select(e => e.Description)));

        var saved = await db.Users.AsNoTracking()
            .SingleAsync(u => u.Email == email, TestContext.Current.CancellationToken);

        Assert.NotNull(saved.PasswordHash);
        Assert.NotEqual(password, saved.PasswordHash);
        Assert.True(await userManager.CheckPasswordAsync(saved, password));
    }

    [Fact]
    public async Task Duplicate_email_is_rejected_by_database()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CampettoDbContext>();

        var email = UniqueEmail();
        var first = NewUser(email);
        var second = NewUser(email);

        first.NormalizedEmail = email.ToUpperInvariant();
        second.NormalizedEmail = email.ToUpperInvariant();

        db.Users.AddRange(first, second);

        var exception = await Assert.ThrowsAsync<DbUpdateException>(
            () => db.SaveChangesAsync(TestContext.Current.CancellationToken));

        var postgresException = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal("EmailIndex", postgresException.ConstraintName);
    }

    private static string UniqueEmail() => $"{Guid.NewGuid():N}@example.com";

    private static User NewUser(string email) => new()
    {
        FirstName = "Mario",
        LastName = "Rossi",
        Email = email,
        UserName = email,
        CreatedAt = DateTimeOffset.UtcNow,
        AgeConfirmedAt = DateTimeOffset.UtcNow,
    };
}
