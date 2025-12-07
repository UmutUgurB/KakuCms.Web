using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Settings.Commands.UpsertCommentSettings
{
    public sealed record UpsertCommentSettingsCommand(
        bool IsEnabled,
        bool RequireApproval,
        bool AllowAnonymous,
        bool RequireEmail,
        bool AllowReplies,
        int MaxDepth,
        bool EnableRecaptcha,
        string? RecaptchaSiteKey,
        string? RecaptchaSecretKey
    ) : IRequest<Result>;
}






