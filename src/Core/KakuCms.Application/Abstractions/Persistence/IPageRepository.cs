using KakuCms.Domain.Entities.Content;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface IPageRepository : IGenericRepository<Page>
    {
        Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);

        Task<Page?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    }
}
