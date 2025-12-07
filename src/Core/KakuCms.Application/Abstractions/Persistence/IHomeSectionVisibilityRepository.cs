using KakuCms.Domain.Entities.Settings;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface IHomeSectionVisibilityRepository : IGenericRepository<HomeSectionVisibility>
    {
        Task<IReadOnlyList<HomeSectionVisibility>> GetAllOrderedAsync(
            CancellationToken cancellationToken = default);

        Task<HomeSectionVisibility?> GetByKeyAsync(
            string key,
            CancellationToken cancellationToken = default);
    }
}
