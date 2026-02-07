using Blog.Application.Features.Categories.Contracts.UpdateCategory;
using Blog.Application.Validation;
using FluentValidation;

namespace Blog.Application.Features.Categories.Validation
{ 
    public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequest>
    {
        public UpdateCategoryRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(60);
            RuleFor(x => x.Slug).NotEmpty().MaximumLength(80)
                .Must(Rules.BeValidSlug);
            RuleFor(x => x.Language).NotEmpty()
                .Must(Rules.BeValidLanguage).WithMessage("Language sadece 'tr' veya 'en' olabilir.");
        }
    }
}
