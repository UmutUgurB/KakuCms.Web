using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Settings;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class HomeSectionVisibilityRepository
        : GenericRepository<HomeSectionVisibility>, IHomeSectionVisibilityRepository
    {
        public HomeSectionVisibilityRepository(AppDbContext context) : base(context) { }

        public async Task<IReadOnlyList<HomeSectionVisibility>> GetAllOrderedAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.HomeSectionVisibilities
                .OrderBy(x => x.Order)
                .ToListAsync(cancellationToken);
        }

        public Task<HomeSectionVisibility?> GetByKeyAsync(
            string key,
            CancellationToken cancellationToken = default)
        {
            return _context.HomeSectionVisibilities
                .FirstOrDefaultAsync(x => x.Key == key, cancellationToken);
        }
    }
}
