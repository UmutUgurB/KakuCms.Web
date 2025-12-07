using KakuCms.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Domain.Entities.Content
{
    public class Tag : AuditableEntity, IAggregateRoot, ISoftDelete
    {
        private Tag() { }

        public Tag(string name, string slug)
        {
            Id = Guid.NewGuid();
            Name = name;
            Slug = slug;
        }

        public string Name { get; private set; } = null!;
        public string Slug { get; private set; } = null!;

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
    }
}
