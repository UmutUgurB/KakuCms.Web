using KakuCms.Application.Common;
using KakuCms.Domain.Enums;
using MediatR;

namespace KakuCms.Application.Features.Pages.Commands.CreatePage
{
    public sealed record CreatePageCommand(
        string Title,
        string Slug,
        string Content,
        PageType PageType,
        string? SeoTitle,
        string? SeoDescription,
        string? HeroTitle,
        string? HeroSubtitle,
        bool Publish,
        bool ShowInMenu
    ) : IRequest<Result<Guid>>;
}
