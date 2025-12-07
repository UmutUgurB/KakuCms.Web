using KakuCms.Domain.Entities.Content;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface ICommentRepository : IGenericRepository<Comment>
    {
        Task<(IReadOnlyList<Comment> Items, int TotalCount)> GetPagedAsync(
            int page,
            int pageSize,
            bool? isApproved = null,
            Guid? postId = null,
            Guid? pageId = null,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Comment>> GetByPostIdAsync(Guid postId, bool onlyApproved = true, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Comment>> GetByPageIdAsync(Guid pageId, bool onlyApproved = true, CancellationToken cancellationToken = default);
        Task<Comment?> GetByIdWithRepliesAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default);
    }
}





