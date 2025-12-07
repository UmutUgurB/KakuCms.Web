using KakuCms.Domain.Common;

namespace KakuCms.Domain.Entities.Settings
{
    public class HomeSectionVisibility : AuditableEntity, IAggregateRoot
    {
        private HomeSectionVisibility() { }

        public HomeSectionVisibility(string key, bool isVisible, int order)
        {
            Id = Guid.NewGuid();
            Key = key;
            IsVisible = isVisible;
            Order = order;
        }

        public string Key { get; private set; } = null!;
        public bool IsVisible { get; private set; }
        public int Order { get; private set; }

        public void SetVisibility(bool visible) => IsVisible = visible;
        public void Reorder(int order) => Order = order;
    }
}
