using KakuCms.Domain.Entities.Identity;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);
    }
}
