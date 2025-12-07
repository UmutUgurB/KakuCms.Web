using KakuCms.Domain.Common;
using KakuCms.Domain.Entities.Media;

namespace KakuCms.Domain.Entities.Content
{

    public class Project : AuditableEntity, IAggregateRoot, ISoftDelete
    {
        private Project() { }

        public Project(
            string title,
            string slug,
            string shortDescription,
            string? fullDescription,
            DateTime? startDate,
            DateTime? endDate,
            Guid? coverImageId = null)
        {
            Id = Guid.NewGuid();
            Title = title;
            Slug = slug;
            ShortDescription = shortDescription;
            FullDescription = fullDescription;
            StartDate = startDate;
            EndDate = endDate;
            CoverImageId = coverImageId;
            IsPublished = true;
        }

        public string Title { get; private set; } = null!;
        public string Slug { get; private set; } = null!;
        public string ShortDescription { get; private set; } = null!;
        public string? FullDescription { get; private set; }

        public DateTime? StartDate { get; private set; }
        public DateTime? EndDate { get; private set; }

        public Guid? CoverImageId { get; private set; }
        public MediaFile? CoverImage { get; private set; }

        public bool IsFeatured { get; private set; }
        public bool IsPublished { get; private set; }

        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }

        public void SetFeatured(bool featured) => IsFeatured = featured;
        public void SetPublished(bool published) => IsPublished = published;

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
