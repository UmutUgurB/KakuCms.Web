namespace KakuCms.Domain.Common
{
    public abstract class AuditableEntity
    {
        public Guid Id { get; protected set; }

        public DateTime CreatedAt { get; protected set; }
        public string? CreatedBy { get; protected set; }

        public DateTime? LastModifiedAt { get; protected set; }
        public string? LastModifiedBy { get; protected set; }


        public void SetCreated(string userId, DateTime now)
        {
            CreatedAt = now;
            CreatedBy = userId;
            LastModifiedAt = now;
            LastModifiedBy = userId;
        }

        public void SetModified(string userId, DateTime now)
        {
            LastModifiedAt = now;
            LastModifiedBy = userId;
        }
    }

}
