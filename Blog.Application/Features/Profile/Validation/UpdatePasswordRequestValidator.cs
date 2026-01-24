using Blog.Application.Features.Profile.Contracts.UpdatePassword;
using FluentValidation;

namespace Blog.Application.Features.Profile.Validation;

public sealed class UpdatePasswordRequestValidator : AbstractValidator<UpdatePasswordRequest>
{
    public UpdatePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(72);

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(72)
            .Matches("[A-Z]").WithMessage("Yeni şifre en az 1 büyük harf içermeli.")
            .Matches("[a-z]").WithMessage("Yeni şifre en az 1 küçük harf içermeli.")
            .Matches("[0-9]").WithMessage("Yeni şifre en az 1 rakam içermeli.");
    }
}
