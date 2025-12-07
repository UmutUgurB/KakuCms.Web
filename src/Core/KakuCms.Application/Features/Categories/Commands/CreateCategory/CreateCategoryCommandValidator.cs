using FluentValidation;

namespace KakuCms.Application.Features.Categories.Commands.CreateCategory
{
    public sealed class CreateCategoryCommandValidator
        : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Slug)
                .NotEmpty()
                .MaximumLength(150);
        }
    }
}
