namespace KakuCms.Domain.Common
{
    public interface ISoftDelete
    {
        bool IsDeleted { get; }
        DateTime? DeletedAt { get; }
        string? DeletedBy { get; }

        void SoftDelete(string userId, DateTime now);
        void Restore();
    }
}
