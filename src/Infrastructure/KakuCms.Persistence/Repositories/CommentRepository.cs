using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Content;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class CommentRepository : GenericRepository<Comment>, ICommentRepository
    {
        public CommentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<(IReadOnlyList<Comment> Items, int TotalCount)> GetPagedAsync(
            int page,
            int pageSize,
            bool? isApproved = null,
            Guid? postId = null,
            Guid? pageId = null,
            CancellationToken cancellationToken = default)
        {
            var query = Table
                .Include(c => c.Post)
                .Include(c => c.Page)
                .Include(c => c.Parent)
                .Where(c => !c.IsDeleted);

            if (isApproved.HasValue)
                query = query.Where(c => c.IsApproved == isApproved.Value);

            if (postId.HasValue)
                query = query.Where(c => c.PostId == postId.Value);

            if (pageId.HasValue)
                query = query.Where(c => c.PageId == pageId.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<IReadOnlyList<Comment>> GetByPostIdAsync(Guid postId, bool onlyApproved = true, CancellationToken cancellationToken = default)
        {
            var query = Table
                .Include(c => c.Replies)
                .Where(c => c.PostId == postId && !c.IsDeleted && c.ParentId == null);

            if (onlyApproved)
                query = query.Where(c => c.IsApproved);

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Comment>> GetByPageIdAsync(Guid pageId, bool onlyApproved = true, CancellationToken cancellationToken = default)
        {
            var query = Table
                .Include(c => c.Replies)
                .Where(c => c.PageId == pageId && !c.IsDeleted && c.ParentId == null);

            if (onlyApproved)
                query = query.Where(c => c.IsApproved);

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<Comment?> GetByIdWithRepliesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Table
                .Include(c => c.Replies)
                .Include(c => c.Post)
                .Include(c => c.Page)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);
        }

        public async Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default)
        {
            return await Table
                .CountAsync(c => !c.IsApproved && !c.IsDeleted, cancellationToken);
        }
    }
}





