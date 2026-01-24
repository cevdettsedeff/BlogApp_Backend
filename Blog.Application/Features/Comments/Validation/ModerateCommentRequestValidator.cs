using Blog.Application.Features.Comments.Contracts.ModerateComment;
using FluentValidation;

namespace Blog.Application.Features.Comments.Validation;

public sealed class ModerateCommentRequestValidator : AbstractValidator<ModerateCommentRequest>
{
    public ModerateCommentRequestValidator()
    {
        RuleFor(x => x.CommentId).NotEmpty();

        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => s is "Pending" or "Approved" or "Spam")
            .WithMessage("Status sadece Pending, Approved veya Spam olabilir.");
    }
}
