using Blog.Application.Features.Settings.Contracts.SetFeaturedPost;
using FluentValidation;

namespace Blog.Application.Features.Settings.Validation;

public sealed class SetFeaturedPostRequestValidator : AbstractValidator<SetFeaturedPostRequest>
{
    public SetFeaturedPostRequestValidator()
    {
        // null olabilir (featured kaldırmak için)
        When(x => x.FeaturedPostId.HasValue, () =>
        {
            RuleFor(x => x.FeaturedPostId!.Value).NotEmpty();
        });
    }
}