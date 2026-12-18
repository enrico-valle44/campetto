using Campetto.Api.Contracts.Auth;

using FluentValidation;

namespace Campetto.Api.Validators.Auth;

public class ResendConfirmationRequestValidator : AbstractValidator<ResendConfirmationRequest>
{
    public ResendConfirmationRequestValidator()
    {
        RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(256);
    }
}
