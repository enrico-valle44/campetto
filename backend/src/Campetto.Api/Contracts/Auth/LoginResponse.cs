namespace Campetto.Api.Contracts.Auth;

public record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt)
{
    public override string ToString() => nameof(LoginResponse);
}
