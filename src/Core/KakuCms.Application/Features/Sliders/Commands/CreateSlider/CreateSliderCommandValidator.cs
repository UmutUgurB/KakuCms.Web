using FluentValidation;

namespace KakuCms.Application.Features.Sliders.Commands.CreateSlider
{
    public sealed class CreateSliderCommandValidator : AbstractValidator<CreateSliderCommand>
    {
        public CreateSliderCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Options.AutoPlayIntervalMs)
                .GreaterThan(0)
                .When(x => x.Options != null);
        }
    }
}
