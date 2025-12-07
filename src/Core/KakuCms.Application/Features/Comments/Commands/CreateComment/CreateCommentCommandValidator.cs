using FluentValidation;

namespace KakuCms.Application.Features.Comments.Commands.CreateComment
{
    public class CreateCommentCommandValidator : AbstractValidator<CreateCommentCommand>
    {
        public CreateCommentCommandValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty()
                .MaximumLength(2000);

            RuleFor(x => x.AuthorName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.AuthorEmail)
                .EmailAddress()
                .When(x => !string.IsNullOrEmpty(x.AuthorEmail))
                .MaximumLength(250);

            RuleFor(x => x.AuthorWebsite)
                .MaximumLength(500)
                .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
                .When(x => !string.IsNullOrEmpty(x.AuthorWebsite))
                .WithMessage("Geçerli bir URL giriniz.");

            RuleFor(x => x)
                .Must(x => x.PostId.HasValue || x.PageId.HasValue)
                .WithMessage("Post veya Page ID'si gereklidir.");
        }
    }
}





