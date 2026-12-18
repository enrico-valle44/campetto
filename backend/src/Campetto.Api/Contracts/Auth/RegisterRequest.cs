namespace Campetto.Api.Contracts.Auth;

public record RegisterRequest(string FirstName, string LastName, string Email, string Password, bool AgeConfirmed)
{
    public override string ToString() => nameof(RegisterRequest);
}
