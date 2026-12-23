namespace Campetto.Api.Contracts.Auth;

public record LoginRequest(string Email, string Password)
{
    public override string ToString() => nameof(LoginRequest);
}
