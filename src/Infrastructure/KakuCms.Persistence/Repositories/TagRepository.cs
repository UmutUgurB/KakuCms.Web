using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Content;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class TagRepository : GenericRepository<Tag>, ITagRepository
    {
        public TagRepository(AppDbContext context) : base(context)
        {
        }

        public Task<bool> SlugExistsAsync(
            string slug,
            CancellationToken cancellationToken = default)
        {
            return _context.Tags.AnyAsync(t => t.Slug == slug, cancellationToken);
        }

        public async Task<IReadOnlyList<Tag>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _context.Tags
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
}
