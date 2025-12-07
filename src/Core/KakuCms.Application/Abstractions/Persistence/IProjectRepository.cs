using KakuCms.Domain.Entities.Content;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);
        Task<(IReadOnlyList<Project> Items, int TotalCount)> GetPagedAsync(
            int page,
            int pageSize,
            bool? isPublished = null,
            bool? isFeatured = null,
            CancellationToken cancellationToken = default);
        Task<Project?> GetByIdWithIncludesAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Project?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    }
}





