using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Settings;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class AdsSettingsRepository
       : GenericRepository<AdsSettings>, IAdsSettingsRepository
    {
        public AdsSettingsRepository(AppDbContext context) : base(context)
        {
        }

        public Task<AdsSettings?> GetCurrentAsync(
            CancellationToken cancellationToken = default)
        {
            return _context.AdsSettings
                .Include(a => a.Scripts)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
