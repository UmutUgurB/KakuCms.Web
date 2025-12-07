using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Settings.Commands.UpsertContactSettings
{
    public sealed record UpsertContactSettingsCommand(
        string Email,
        string? Phone,
        string? Address,
        string? WorkingHours,
        string? GoogleMapsUrl,
        string? FacebookUrl,
        string? TwitterUrl,
        string? InstagramUrl,
        string? LinkedInUrl,
        string? YouTubeUrl,
        bool ShowContactForm
    ) : IRequest<Result>;
}






