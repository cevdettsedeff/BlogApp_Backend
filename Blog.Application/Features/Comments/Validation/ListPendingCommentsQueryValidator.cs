using Blog.Application.Features.Comments.Contracts.ListPendingComments;
using FluentValidation;

namespace Blog.Application.Features.Comments.Validation;

public sealed class ListPendingCommentsQueryValidator : AbstractValidator<ListPendingCommentsQuery>
{
    public ListPendingCommentsQueryValidator()
    {
        RuleFor(x => x.Paging.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100);
    }
}
