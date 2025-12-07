using FluentValidation;

namespace KakuCms.Application.Features.MenuItems.Commands.CreateMenuItem
{
    public class CreateMenuItemCommandValidator : AbstractValidator<CreateMenuItemCommand>
    {
        public CreateMenuItemCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Url)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(0);
        }
    }
}






