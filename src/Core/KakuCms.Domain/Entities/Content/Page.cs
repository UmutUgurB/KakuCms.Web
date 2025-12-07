using KakuCms.Domain.Common;
using KakuCms.Domain.Enums;

namespace KakuCms.Domain.Entities.Content
{
    public class Page : AuditableEntity, IAggregateRoot, ISoftDelete
    {
        private Page() { }

        public Page(string title, string slug, string content, PageType pageType = PageType.Standard)
        {
            Id = Guid.NewGuid();
            Title = title;
            Slug = slug;
            Content = content;
            PageType = pageType;
            Status = PostStatus.Draft;
        }

        public string Title { get; private set; } = null!;
        public string Slug { get; private set; } = null!;
        public string Content { get; private set; } = null!;

        public PageType PageType { get; private set; }


        public string? SeoTitle { get; private set; }
        public string? SeoDescription { get; private set; }

        public string? HeroTitle { get; private set; }
        public string? HeroSubtitle { get; private set; }

        public PostStatus Status { get; private set; }
        public DateTime? PublishedAt { get; private set; }

        public bool ShowInMenu { get; private set; }

        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }

        public void Publish(DateTime now)
        {
            Status = PostStatus.Published;
            PublishedAt = now;
        }

        public void UpdateContent(string title, string slug, string content)
        {
            Title = title;
            Slug = slug;
            Content = content;
        }

        public void UpdateSeo(string? seoTitle, string? seoDescription)
        {
            SeoTitle = seoTitle;
            SeoDescription = seoDescription;
        }

        public void UpdateHero(string? heroTitle, string? heroSubtitle)
        {
            HeroTitle = heroTitle;
            HeroSubtitle = heroSubtitle;
        }

        public void SoftDelete(string userId, DateTime now)
        {
            IsDeleted = true;
            DeletedAt = now;
            DeletedBy = userId;
        }

        public void Restore()
        {
            IsDeleted = false;
            DeletedAt = null;
            DeletedBy = null;
        }

        public void SetShowInMenu(bool showInMenu) => ShowInMenu = showInMenu;
    }
}
