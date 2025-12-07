using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Content;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class SliderRepository : GenericRepository<Slider>, ISliderRepository
    {
        public SliderRepository(AppDbContext context) : base(context)
        {
        }

        public Task<Slider?> GetByIdWithItemsAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return _context.Sliders
                .Include(s => s.Items)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<Slider>> GetAllWithItemsAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.Sliders
                .Include(s => s.Items)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
}
