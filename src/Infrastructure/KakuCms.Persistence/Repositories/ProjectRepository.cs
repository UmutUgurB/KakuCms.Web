using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Content;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        public ProjectRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default)
        {
            return await Table.AnyAsync(p => p.Slug == slug && !p.IsDeleted, cancellationToken);
        }

        public async Task<(IReadOnlyList<Project> Items, int TotalCount)> GetPagedAsync(
            int page,
            int pageSize,
            bool? isPublished = null,
            bool? isFeatured = null,
            CancellationToken cancellationToken = default)
        {
            var query = Table
                .Include(p => p.CoverImage)
                .Where(p => !p.IsDeleted);

            if (isPublished.HasValue)
                query = query.Where(p => p.IsPublished == isPublished.Value);

            if (isFeatured.HasValue)
                query = query.Where(p => p.IsFeatured == isFeatured.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<Project?> GetByIdWithIncludesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Table
                .Include(p => p.CoverImage)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);
        }

        public async Task<Project?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
        {
            return await Table
                .Include(p => p.CoverImage)
                .FirstOrDefaultAsync(p => p.Slug == slug && !p.IsDeleted, cancellationToken);
        }
    }
}





