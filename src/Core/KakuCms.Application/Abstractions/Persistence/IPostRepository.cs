using KakuCms.Domain.Entities.Content;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface IPostRepository : IGenericRepository<Post>
    {
        Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);
        Task<(IReadOnlyList<Post> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken);
       Task<Post?> GetByIdWithIncludesAsync(Guid id, CancellationToken cancellationToken);
    }
}
