using KakuCms.Domain.Entities.Settings;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface IThemeSettingsRepository : IGenericRepository<ThemeSettings>
    {
        Task<ThemeSettings?> GetCurrentAsync(CancellationToken cancellationToken = default);
    }
}
