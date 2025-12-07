using KakuCms.Domain.Common;
using KakuCms.Domain.Entities.Media;

namespace KakuCms.Domain.Entities.Content
{
    public class SliderItem : AuditableEntity, ISoftDelete
    {
        private SliderItem() { }

        public SliderItem(
            Guid sliderId,
            string title,
            string? subTitle,
            string? buttonText,
            string? buttonUrl,
            Guid? mediaFileId,
            int order)
        {
            Id = Guid.NewGuid();
            SliderId = sliderId;
            Title = title;
            SubTitle = subTitle;
            ButtonText = buttonText;
            ButtonUrl = buttonUrl;
            MediaFileId = mediaFileId;
            Order = order;
            IsVisible = true;
        }

        public Guid SliderId { get; private set; }
        public Slider Slider { get; private set; } = null!;

        public string Title { get; private set; } = null!;
        public string? SubTitle { get; private set; }
        public string? ButtonText { get; private set; }
        public string? ButtonUrl { get; private set; }

        public Guid? MediaFileId { get; private set; }
        public MediaFile? MediaFile { get; private set; }

        public int Order { get; private set; }
        public bool IsVisible { get; private set; }

        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }

        public void SetVisibility(bool visible) => IsVisible = visible;

        public void Reorder(int order) => Order = order;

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
