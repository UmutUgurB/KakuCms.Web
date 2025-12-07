using KakuCms.Domain.Common;

namespace KakuCms.Domain.Entities.Content
{
    public class Comment : AuditableEntity, IAggregateRoot, ISoftDelete
    {
        private Comment() { }

        public Comment(
            string content,
            string authorName,
            string? authorEmail,
            Guid? postId,
            Guid? pageId,
            Guid? parentId = null)
        {
            Id = Guid.NewGuid();
            Content = content;
            AuthorName = authorName;
            AuthorEmail = authorEmail;
            PostId = postId;
            PageId = pageId;
            ParentId = parentId;
            IsApproved = false;
            IsDeleted = false;
        }

        public string Content { get; private set; } = null!;
        public string AuthorName { get; private set; } = null!;
        public string? AuthorEmail { get; private set; }
        public string? AuthorWebsite { get; private set; }

        public Guid? PostId { get; private set; }
        public Post? Post { get; private set; }

        public Guid? PageId { get; private set; }
        public Page? Page { get; private set; }

        public Guid? ParentId { get; private set; }
        public Comment? Parent { get; private set; }
        public ICollection<Comment> Replies { get; private set; } = new List<Comment>();

        public bool IsApproved { get; private set; }
        public DateTime? ApprovedAt { get; private set; }
        public string? ApprovedBy { get; private set; }

        public string? IpAddress { get; private set; }
        public string? UserAgent { get; private set; }

        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }

        public void Approve(string userId, DateTime now)
        {
            IsApproved = true;
            ApprovedAt = now;
            ApprovedBy = userId;
        }

        public void Reject()
        {
            IsApproved = false;
            ApprovedAt = null;
            ApprovedBy = null;
        }

        public void UpdateContent(string content)
        {
            Content = content;
        }

        public void SetMetadata(string? ipAddress, string? userAgent)
        {
            IpAddress = ipAddress;
            UserAgent = userAgent;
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





