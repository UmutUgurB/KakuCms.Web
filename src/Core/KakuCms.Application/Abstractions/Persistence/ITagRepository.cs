using KakuCms.Domain.Entities.Content;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface ITagRepository : IGenericRepository<Tag>
    {
        Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Tag>> GetAllAsync(CancellationToken cancellationToken);
    }
}
