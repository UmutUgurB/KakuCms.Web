using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Content;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class PostRepository : GenericRepository<Post>, IPostRepository
    {
        public PostRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Post?> GetByIdWithIncludesAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Posts
    .Include(p => p.Categories)
    .Include(p => p.Tags)
    .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<(IReadOnlyList<Post> Items, int TotalCount)> GetPagedAsync(
    int page,
    int pageSize,
    string? search,
    CancellationToken cancellationToken)
        {
            var query = _context.Posts
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Title.Contains(search) ||
                    x.Slug.Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default)
        {
            return _context.Posts.AnyAsync(p => p.Slug == slug, cancellationToken);
        }
    }
}
