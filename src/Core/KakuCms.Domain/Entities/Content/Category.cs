using KakuCms.Domain.Common;

namespace KakuCms.Domain.Entities.Content
{
    public class Category : AuditableEntity, IAggregateRoot, ISoftDelete
    {
        private Category() { }

        public Category(string name, string slug, string? description = null, Guid? parentId = null)
        {
            Id = Guid.NewGuid();
            Name = name;
            Slug = slug;
            Description = description;
            ParentId = parentId;
        }

        public string Name { get; private set; } = null!;
        public string Slug { get; private set; } = null!;
        public string? Description { get; private set; }

        public Guid? ParentId { get; private set; }
        public Category? Parent { get; private set; }
        public ICollection<Category> Children { get; private set; } = new List<Category>();

        public ICollection<Post> Posts { get; private set; } = new List<Post>();


        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }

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

        public void Rename(string name, string slug)
        {
            Name = name;
            Slug = slug;
        }
    }
}
