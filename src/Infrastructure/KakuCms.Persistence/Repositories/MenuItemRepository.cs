using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Content;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class MenuItemRepository : GenericRepository<MenuItem>, IMenuItemRepository
    {
        public MenuItemRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<MenuItem>> GetTreeAsync(CancellationToken cancellationToken = default)
        {
            return await Table
                .Include(m => m.Children)
                .Where(m => m.ParentId == null && !m.IsDeleted)
                .OrderBy(m => m.Order)
                .ToListAsync(cancellationToken);
        }

        public async Task<MenuItem?> GetByIdWithChildrenAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Table
                .Include(m => m.Children)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, cancellationToken);
        }
    }
}





