using KakuCms.Domain.Entities.Content;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface IMenuItemRepository : IGenericRepository<MenuItem>
    {
        Task<IReadOnlyList<MenuItem>> GetTreeAsync(CancellationToken cancellationToken = default);
        Task<MenuItem?> GetByIdWithChildrenAsync(Guid id, CancellationToken cancellationToken = default);
    }
}





