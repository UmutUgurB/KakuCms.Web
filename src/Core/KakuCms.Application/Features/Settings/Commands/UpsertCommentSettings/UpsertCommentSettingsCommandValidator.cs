using FluentValidation;

namespace KakuCms.Application.Features.Settings.Commands.UpsertCommentSettings
{
    public class UpsertCommentSettingsCommandValidator : AbstractValidator<UpsertCommentSettingsCommand>
    {
        public UpsertCommentSettingsCommandValidator()
        {
            RuleFor(x => x.MaxDepth)
                .GreaterThan(0)
                .LessThanOrEqualTo(10)
                .WithMessage("MaxDepth must be between 1 and 10");

            When(x => x.EnableRecaptcha, () =>
            {
                RuleFor(x => x.RecaptchaSiteKey)
                    .NotEmpty()
                    .WithMessage("RecaptchaSiteKey is required when Recaptcha is enabled");

                RuleFor(x => x.RecaptchaSecretKey)
                    .NotEmpty()
                    .WithMessage("RecaptchaSecretKey is required when Recaptcha is enabled");
            });
        }
    }
}






