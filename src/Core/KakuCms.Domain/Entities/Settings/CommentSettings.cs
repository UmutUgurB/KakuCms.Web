using KakuCms.Domain.Common;

namespace KakuCms.Domain.Entities.Settings
{
    public class CommentSettings : AuditableEntity, IAggregateRoot
    {
        private CommentSettings() { }

        public CommentSettings(
            bool isEnabled,
            bool requireApproval,
            bool allowAnonymous,
            bool requireEmail,
            bool allowReplies,
            int maxDepth = 3)
        {
            Id = Guid.NewGuid();
            IsEnabled = isEnabled;
            RequireApproval = requireApproval;
            AllowAnonymous = allowAnonymous;
            RequireEmail = requireEmail;
            AllowReplies = allowReplies;
            MaxDepth = maxDepth;
        }

        public bool IsEnabled { get; private set; }
        public bool RequireApproval { get; private set; }
        public bool AllowAnonymous { get; private set; }
        public bool RequireEmail { get; private set; }
        public bool AllowReplies { get; private set; }
        public int MaxDepth { get; private set; }
        public bool EnableRecaptcha { get; private set; }
        public string? RecaptchaSiteKey { get; private set; }
        public string? RecaptchaSecretKey { get; private set; }

        public void UpdateSettings(
            bool isEnabled,
            bool requireApproval,
            bool allowAnonymous,
            bool requireEmail,
            bool allowReplies,
            int maxDepth)
        {
            IsEnabled = isEnabled;
            RequireApproval = requireApproval;
            AllowAnonymous = allowAnonymous;
            RequireEmail = requireEmail;
            AllowReplies = allowReplies;
            MaxDepth = maxDepth;
        }

        public void ConfigureRecaptcha(bool enable, string? siteKey, string? secretKey)
        {
            EnableRecaptcha = enable;
            RecaptchaSiteKey = siteKey;
            RecaptchaSecretKey = secretKey;
        }
    }
}






