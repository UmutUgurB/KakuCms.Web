using KakuCms.Domain.Common;
using KakuCms.Domain.Entities.Media;
using KakuCms.Domain.Enums;

namespace KakuCms.Domain.Entities.Content
{
    public class Post : AuditableEntity, IAggregateRoot, ISoftDelete
    {
        private Post() { }

        public Post(string title, string slug, string content, Guid authorId)
        {
            Id = Guid.NewGuid();
            Title = title;
            Slug = slug;
            Content = content;
            AuthorId = authorId;
            Status = PostStatus.Draft;
        }

        public string Title { get; private set; } = null!;
        public string Slug { get; private set; } = null!;
        public string Content { get; private set; } = null!;
        public string? Summary { get; private set; }

        public Guid AuthorId { get; private set; }
        public PostStatus Status { get; private set; }
        public DateTime? PublishedAt { get; private set; }

        public Guid? CoverImageId { get; private set; }
        public MediaFile? CoverImage { get; private set; }

        public ICollection<Category> Categories { get; private set; } = new List<Category>();
        public ICollection<Tag> Tags { get; private set; } = new List<Tag>();

        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }

        public void Publish(DateTime now)
        {
            Status = PostStatus.Published;
            PublishedAt = now;
        }

        public void Update(string title, string slug, string content, string? summary)
        {
            Title = title;
            Slug = slug;
            Content = content;
            Summary = summary;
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
    }
}
