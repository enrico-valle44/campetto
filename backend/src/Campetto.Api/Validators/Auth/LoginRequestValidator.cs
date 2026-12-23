using Campetto.Api.Contracts.Auth;
using Campetto.Domain.Entities;

using FluentValidation;

namespace Campetto.Api.Validators.Auth;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(r => r.Password).NotEmpty().MaximumLength(User.PasswordMaxLength);
    }
}
