using Blog.Application.Features.Comments.Contracts.ListCommentsByPost;
using FluentValidation;

namespace Blog.Application.Features.Comments.Validation;

public sealed class ListCommentsByPostQueryValidator : AbstractValidator<ListCommentsByPostQuery>
{
    public ListCommentsByPostQueryValidator()
    {
        RuleFor(x => x.PostId).NotEmpty();
        RuleFor(x => x.Paging.Page).GreaterThan(0);
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100);
    }
}
