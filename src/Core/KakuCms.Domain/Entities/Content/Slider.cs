using KakuCms.Domain.Common;
using KakuCms.Domain.ValueObjects;

namespace KakuCms.Domain.Entities.Content
{
    public class Slider : AuditableEntity, IAggregateRoot, ISoftDelete
    {
        private readonly List<SliderItem> _items = new();

        private Slider() { }

        public Slider(string name, SliderOptions options)
        {
            Id = Guid.NewGuid();
            Name = name;
            Options = options;
            IsActive = true;
        }

        public string Name { get; private set; } = null!;
        public bool IsActive { get; private set; }

        public SliderOptions Options { get; private set; } = null!;

        public IReadOnlyCollection<SliderItem> Items => _items.AsReadOnly();

        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }

        public SliderItem AddItem(
            string title,
            string? subTitle,
            string? buttonText,
            string? buttonUrl,
            Guid? mediaFileId,
            int order)
        {
            var item = new SliderItem(
                sliderId: Id,
                title: title,
                subTitle: subTitle,
                buttonText: buttonText,
                buttonUrl: buttonUrl,
                mediaFileId: mediaFileId,
                order: order);

            _items.Add(item);
            return item;
        }

        public void UpdateOptions(SliderOptions options)
        {
            Options = options;
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;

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
        public void Rename(string name)
        {
            Name = name;
        }
    }
}
