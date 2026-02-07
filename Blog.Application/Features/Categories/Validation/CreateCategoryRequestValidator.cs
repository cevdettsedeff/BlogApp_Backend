using Blog.Application.Features.Categories.Contracts.CreateCategory;
using Blog.Application.Validation;
using FluentValidation;

namespace Blog.Application.Features.Categories.Validation
{
    public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
    {
        public CreateCategoryRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(60);
            RuleFor(x => x.Slug).NotEmpty().MaximumLength(80)
                .Must(Rules.BeValidSlug).WithMessage("Slug kebab-case olmalı. (ornegin: yazilim-kariyer)");
            RuleFor(x => x.Language).NotEmpty()
                .Must(Rules.BeValidLanguage).WithMessage("Language sadece 'tr' veya 'en' olabilir.");
        }
    }
}
