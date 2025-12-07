using KakuCms.Domain.Enums;

namespace KakuCms.Application.Features.Pages.Dtos
{
    public class PageDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = null!;
        public string Slug { get; init; } = null!;
        public string Content { get; init; } = null!;

        public PageType PageType { get; init; }

        public string? SeoTitle { get; init; }
        public string? SeoDescription { get; init; }

        public string? HeroTitle { get; init; }
        public string? HeroSubtitle { get; init; }

        public PostStatus Status { get; init; }
        public DateTime? PublishedAt { get; init; }

        public bool ShowInMenu { get; init; }
    }
}
