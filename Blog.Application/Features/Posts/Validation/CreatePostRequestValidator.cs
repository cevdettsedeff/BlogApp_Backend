using Blog.Application.Features.Posts.Contracts.CreatePost;
using Blog.Application.Validation;
using FluentValidation;

namespace Blog.Application.Features.Posts;

public class CreatePostRequestValidator : AbstractValidator<CreatePostRequest>
{
    public CreatePostRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(140);
        RuleFor(x => x.Summary).NotEmpty().MaximumLength(400);
        RuleFor(x => x.Content).NotEmpty().MinimumLength(50);

        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.AuthorId).NotEmpty();

        RuleFor(x => x.CoverImageUrl)
            .Must(Rules.BeValidOptionalUrl)
            .WithMessage("CoverImageUrl geçerli bir URL olmalı.");

        When(x => !string.IsNullOrWhiteSpace(x.Language), () =>
        {
            RuleFor(x => x.Language)
                .Must(Rules.BeValidLanguage)
                .WithMessage("Language sadece 'tr' veya 'en' olabilir.");
        });
    }
}
