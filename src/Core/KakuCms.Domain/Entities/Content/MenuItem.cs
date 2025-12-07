using KakuCms.Domain.Common;

namespace KakuCms.Domain.Entities.Content
{
    public class MenuItem : AuditableEntity, IAggregateRoot, ISoftDelete
    {
        private MenuItem() { }

        public MenuItem(string title, string url, int order, Guid? parentId = null)
        {
            Id = Guid.NewGuid();
            Title = title;
            Url = url;
            Order = order;
            ParentId = parentId;
            IsActive = true;
        }

        public string Title { get; private set; } = null!;
        public string Url { get; private set; } = null!;
        public int Order { get; private set; }

        public bool IsActive { get; private set; }

        public Guid? ParentId { get; private set; }
        public MenuItem? Parent { get; private set; }
        public ICollection<MenuItem> Children { get; private set; } = new List<MenuItem>();

        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }

        public void Reorder(int order) => Order = order;
        public void SetActive(bool active) => IsActive = active;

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
