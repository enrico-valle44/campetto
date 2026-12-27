using System.Security.Cryptography;
using System.Text;

using Campetto.Api.Options;
using Campetto.Domain.Entities;
using Campetto.Infrastructure.Persistence;

using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Campetto.Api.Services;

public record IssuedRefreshToken(string Value, DateTimeOffset ExpiresAt)
{
    public override string ToString() => nameof(IssuedRefreshToken);
}
public class RefreshTokenService(CampettoDbContext db, IOptions<RefreshTokenOptions> options)
{
    public async Task<IssuedRefreshToken> StartSessionAsync(Guid userId, CancellationToken cancellationToken)
    {
        var sessionExpiresAt = DateTimeOffset.UtcNow.Add(options.Value.SessionLifetime);
        var token = AddToken(userId, Guid.CreateVersion7(), sessionExpiresAt);

        await db.SaveChangesAsync(cancellationToken);
        return token;
    }

    private IssuedRefreshToken AddToken(Guid userId, Guid sessionId, DateTimeOffset sessionExpiresAt)
    {
        var now = DateTimeOffset.UtcNow;
        var value = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

        var expiresAt = now.Add(options.Value.TokenLifetime);
        if (expiresAt > sessionExpiresAt)
        {
            expiresAt = sessionExpiresAt;
        }
        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = userId,
            SessionId = sessionId,
            TokenHash = Hash(value),
            CreatedAt = now,
            ExpiresAt = expiresAt,
            SessionExpiresAt = sessionExpiresAt
        });

        return new IssuedRefreshToken(value, expiresAt);
    }
    private static string Hash(string value) =>
       Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
