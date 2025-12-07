using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Media;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class MediaFileRepository
        : GenericRepository<MediaFile>, IMediaFileRepository
    {
        public MediaFileRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<(IReadOnlyList<MediaFile> Items, int TotalCount)>
            GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = _context.MediaFiles.AsNoTracking().OrderByDescending(m => m.CreatedAt);

            var total = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, total);
        }
    }
}
