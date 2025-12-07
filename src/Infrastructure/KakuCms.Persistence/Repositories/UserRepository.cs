using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Domain.Entities.Identity;
using KakuCms.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            return _context.Users
                .FirstOrDefaultAsync(u => u.UserName == userName && u.IsActive, cancellationToken);
        }
    }
}
