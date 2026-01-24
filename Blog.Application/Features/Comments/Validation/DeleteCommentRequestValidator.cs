using Blog.Application.Features.Comments.Contracts.DeleteComment;
using FluentValidation;

namespace Blog.Application.Features.Comments.Validation;

public sealed class DeleteCommentRequestValidator : AbstractValidator<DeleteCommentRequest>
{
    public DeleteCommentRequestValidator()
    {
        RuleFor(x => x.CommentId).NotEmpty();
    }
}
