using KakuCms.Application.Common;
using KakuCms.Domain.Enums;
using MediatR;

namespace KakuCms.Application.Features.Pages.Commands.UpdatePage
{
    public sealed record UpdatePageCommand(
        Guid Id,
        string Title,
        string Slug,
        string Content,
        PageType PageType,
        string? SeoTitle,
        string? SeoDescription,
        string? HeroTitle,
        string? HeroSubtitle,
        bool ShowInMenu
    ) : IRequest<Result>;
}
