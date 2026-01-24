using Blog.Application.Features.Comments.Contracts.CreateComment;
using FluentValidation;

namespace Blog.Application.Features.Comments.Validation;

public sealed class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentRequestValidator()
    {
        RuleFor(x => x.PostId).NotEmpty();
        RuleFor(x => x.Content).NotEmpty().MaximumLength(1000);

        // Ya loginli (UserId) ya da guest (GuestName+GuestEmail) olmalı
        RuleFor(x => x)
            .Must(x =>
            {
                var hasUser = x.UserId.HasValue;
                var hasGuest = !string.IsNullOrWhiteSpace(x.GuestName)
                               && !string.IsNullOrWhiteSpace(x.GuestEmail);
                return hasUser ^ hasGuest;
            })
            .WithMessage("Yorum ya UserId ile ya da GuestName+GuestEmail ile gönderilmeli.");

        When(x => !x.UserId.HasValue, () =>
        {
            RuleFor(x => x.GuestName)
                .NotEmpty()
                .MaximumLength(80);

            RuleFor(x => x.GuestEmail)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(120);
        });
    }
}
