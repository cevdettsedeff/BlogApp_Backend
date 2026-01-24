using Blog.Application.Features.Auth.Contracts.Register;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(80);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(120);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(72)
            .Matches("[A-Z]").WithMessage("En az 1 büyük harf içermeli.")
            .Matches("[a-z]").WithMessage("En az 1 küçük harf içermeli.")
            .Matches("[0-9]").WithMessage("En az 1 rakam içermeli.");
    }
}
