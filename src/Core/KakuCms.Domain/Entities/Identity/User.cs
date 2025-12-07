using KakuCms.Domain.Common;

namespace KakuCms.Domain.Entities.Identity
{
    public class User : AuditableEntity, IAggregateRoot
    {
        private User() { }

        public User(string userName, string email, string passwordHash)
        {
            Id = Guid.NewGuid();
            UserName = userName;
            Email = email;
            PasswordHash = passwordHash;
        }

        public string UserName { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;

        public bool IsActive { get; private set; } = true;

        public void Deactivate() => IsActive = false;

        public void ChangePassword(string newHash) => PasswordHash = newHash;
    }
}
