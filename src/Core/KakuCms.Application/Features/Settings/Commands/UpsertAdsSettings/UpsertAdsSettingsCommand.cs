using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Settings.Commands.UpsertAdsSettings
{
    public sealed record UpsertAdsSettingsCommand(
        bool IsGoogleAdsEnabled,
        string? GoogleAdsClientId,
        string? GoogleAdsScript
    ) : IRequest<Result>;
}
