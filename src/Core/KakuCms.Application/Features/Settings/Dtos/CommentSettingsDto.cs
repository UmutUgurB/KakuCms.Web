namespace KakuCms.Application.Features.Settings.Dtos
{
    public class CommentSettingsDto
    {
        public Guid Id { get; set; }
        public bool IsEnabled { get; set; }
        public bool RequireApproval { get; set; }
        public bool AllowAnonymous { get; set; }
        public bool RequireEmail { get; set; }
        public bool AllowReplies { get; set; }
        public int MaxDepth { get; set; }
        public bool EnableRecaptcha { get; set; }
        public string? RecaptchaSiteKey { get; set; }
    }
}






