namespace Campetto.Api.Contracts.Auth;

public record ResendConfirmationRequest(string Email)
{
    public override string ToString() => nameof(ResendConfirmationRequest);
}
