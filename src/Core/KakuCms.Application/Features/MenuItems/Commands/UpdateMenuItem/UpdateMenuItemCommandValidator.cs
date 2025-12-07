using FluentValidation;

namespace KakuCms.Application.Features.MenuItems.Commands.UpdateMenuItem
{
    public class UpdateMenuItemCommandValidator : AbstractValidator<UpdateMenuItemCommand>
    {
        public UpdateMenuItemCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();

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






