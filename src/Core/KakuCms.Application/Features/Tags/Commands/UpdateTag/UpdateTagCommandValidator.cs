using FluentValidation;

namespace KakuCms.Application.Features.Tags.Commands.UpdateTag
{
    public sealed class UpdateTagCommandValidator
        : AbstractValidator<UpdateTagCommand>
    {
        public UpdateTagCommandValidator()
        {
            RuleFor(x => x.Id).NotEqual(Guid.Empty);

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Slug)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
