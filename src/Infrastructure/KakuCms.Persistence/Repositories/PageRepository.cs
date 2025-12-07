using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Content;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class PageRepository : GenericRepository<Page>, IPageRepository
    {
        public PageRepository(AppDbContext context) : base(context)
        {
        }

        public Task<bool> SlugExistsAsync(
            string slug,
            CancellationToken cancellationToken = default)
        {
            return _context.Pages.AnyAsync(p => p.Slug == slug, cancellationToken);
        }

        public Task<Page?> GetBySlugAsync(
            string slug,
            CancellationToken cancellationToken = default)
        {
            return _context.Pages
                .FirstOrDefaultAsync(p => p.Slug == slug, cancellationToken);
        }
    }
}
