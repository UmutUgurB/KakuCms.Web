using FluentValidation;

namespace KakuCms.Application.Features.Sliders.Commands.UpdateSlider
{
    public sealed class UpdateSliderCommandValidator : AbstractValidator<UpdateSliderCommand>
    {
        public UpdateSliderCommandValidator()
        {
            RuleFor(x => x.Id).NotEqual(Guid.Empty);

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Options.AutoPlayIntervalMs)
                .GreaterThan(0);
        }
    }
}
