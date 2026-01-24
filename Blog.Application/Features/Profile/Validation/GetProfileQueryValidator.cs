using Blog.Application.Features.Profile.Contracts.GetProfile;
using FluentValidation;

namespace Blog.Application.Features.Profile.Validation;

public sealed class GetProfileQueryValidator : AbstractValidator<GetProfileQuery>
{
    public GetProfileQueryValidator()
    {
        // boş query; burada henüz kural yok.
    }
}
