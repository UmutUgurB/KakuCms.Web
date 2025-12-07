using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Settings;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class ThemeSettingsRepository
        : GenericRepository<ThemeSettings>, IThemeSettingsRepository
    {
        public ThemeSettingsRepository(AppDbContext context) : base(context)
        {
        }

        public Task<ThemeSettings?> GetCurrentAsync(
            CancellationToken cancellationToken = default)
        {
            return _context.ThemeSettings
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
