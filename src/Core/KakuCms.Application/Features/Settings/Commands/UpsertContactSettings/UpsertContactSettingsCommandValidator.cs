using FluentValidation;

namespace KakuCms.Application.Features.Settings.Commands.UpsertContactSettings
{
    public class UpsertContactSettingsCommandValidator : AbstractValidator<UpsertContactSettingsCommand>
    {
        public UpsertContactSettingsCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(200);

            RuleFor(x => x.Phone)
                .MaximumLength(50);

            RuleFor(x => x.Address)
                .MaximumLength(500);

            RuleFor(x => x.WorkingHours)
                .MaximumLength(200);

            RuleFor(x => x.GoogleMapsUrl)
                .MaximumLength(500);

            RuleFor(x => x.FacebookUrl)
                .MaximumLength(300);

            RuleFor(x => x.TwitterUrl)
                .MaximumLength(300);

            RuleFor(x => x.InstagramUrl)
                .MaximumLength(300);

            RuleFor(x => x.LinkedInUrl)
                .MaximumLength(300);

            RuleFor(x => x.YouTubeUrl)
                .MaximumLength(300);
        }
    }
}






