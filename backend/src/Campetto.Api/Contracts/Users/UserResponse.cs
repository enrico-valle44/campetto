namespace Campetto.Api.Contracts.Users;

public record UserResponse (Guid Id, string Email, string FirstName, string? LastName)
{
    public override string ToString() => nameof(UserResponse);
}
