using KakuCms.Domain.Entities.Content;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Category>> GetAllWithChildrenAsync(CancellationToken cancellationToken);
    }
}

