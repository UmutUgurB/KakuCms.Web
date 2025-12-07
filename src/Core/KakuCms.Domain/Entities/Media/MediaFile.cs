using KakuCms.Domain.Common;
using KakuCms.Domain.Enums;

namespace KakuCms.Domain.Entities.Media
{
    public class MediaFile : AuditableEntity, IAggregateRoot, ISoftDelete
    {
        private MediaFile() { }

        public MediaFile(string fileName, string url, MediaType type, long sizeBytes, string contentType)
        {
            Id = Guid.NewGuid();
            FileName = fileName;
            Url = url;
            MediaType = type;
            SizeBytes = sizeBytes;
            ContentType = contentType;
        }

        public string FileName { get; private set; } = null!;
        public string Url { get; private set; } = null!;
        public MediaType MediaType { get; private set; }
        public long SizeBytes { get; private set; }
        public string ContentType { get; private set; } = null!;
        public string? AltText { get; private set; }
        public string? Title { get; private set; }

        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }

        public void UpdateMeta(string? altText, string? title)
        {
            AltText = altText;
            Title = title;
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
