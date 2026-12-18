using Campetto.Api.Contracts.Auth;
using Campetto.Domain.Entities;

using FluentValidation;

namespace Campetto.Api.Validators.Auth;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(r => r.FirstName).NotEmpty().MaximumLength(User.NameMaxLength);
        RuleFor(r => r.LastName).NotEmpty().MaximumLength(User.NameMaxLength);
        RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(r => r.Password)
            .NotEmpty()
            .MinimumLength(User.PasswordMinLength)
            .MaximumLength(User.PasswordMaxLength);
        RuleFor(r => r.AgeConfirmed).Equal(true);
    }
}
