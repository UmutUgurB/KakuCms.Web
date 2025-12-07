using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Content;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Category>> GetAllWithChildrenAsync(
            CancellationToken cancellationToken)
        {
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public Task<bool> SlugExistsAsync(
            string slug,
            CancellationToken cancellationToken = default)
        {
            return _context.Categories.AnyAsync(
                c => c.Slug == slug,
                cancellationToken);
        }
    }
}
