using KakuCms.Application.Common;
using KakuCms.Application.Features.Settings.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Settings.Queries.GetAdsSettings
{
    public sealed record GetAdsSettingsQuery
        : IRequest<Result<AdsSettingsDto>>;
}
