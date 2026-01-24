using Blog.Application.Features.Comments.Contracts.ListCommentsByPost;
using FluentValidation;

namespace Blog.Application.Features.Comments.Validation;

public sealed class ListCommentsByPostQueryValidator : AbstractValidator<ListCommentsByPostQuery>
{
    public ListCommentsByPostQueryValidator()
    {
        RuleFor(x => x.PostId).NotEmpty();
    }
}
