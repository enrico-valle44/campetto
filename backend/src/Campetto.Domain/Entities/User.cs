
using Microsoft.AspNetCore.Identity;

namespace Campetto.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public const int NameMaxLength = 100;
    public const int PasswordMinLength = 12;
    public const int PasswordMaxLength = 128;
    public required string FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset AgeConfirmedAt { get; init; }   
}
