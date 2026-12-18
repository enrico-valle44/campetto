namespace Campetto.Api.Contracts.Auth;

public record ConfirmEmailRequest(Guid UserId, string Token)
{
    public override string ToString() => nameof(ConfirmEmailRequest);
}
