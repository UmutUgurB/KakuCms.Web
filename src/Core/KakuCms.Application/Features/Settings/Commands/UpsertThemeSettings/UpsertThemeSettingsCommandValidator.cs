using FluentValidation;

namespace KakuCms.Application.Features.Settings.Commands.UpsertThemeSettings
{
    public sealed class UpsertThemeSettingsCommandValidator
        : AbstractValidator<UpsertThemeSettingsCommand>
    {
        public UpsertThemeSettingsCommandValidator()
        {
            RuleFor(x => x.PrimaryColor).NotEmpty();
            RuleFor(x => x.SecondaryColor).NotEmpty();
            RuleFor(x => x.BackgroundColor).NotEmpty();
            RuleFor(x => x.TextColor).NotEmpty();
        }
    }
}
