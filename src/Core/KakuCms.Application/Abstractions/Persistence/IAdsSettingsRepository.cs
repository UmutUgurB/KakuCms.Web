using KakuCms.Domain.Entities.Settings;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface IAdsSettingsRepository : IGenericRepository<AdsSettings>
    {
        Task<AdsSettings?> GetCurrentAsync(CancellationToken cancellationToken = default);
    }
}
