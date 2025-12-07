using KakuCms.Application.Common;
using KakuCms.Application.Features.Settings.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Settings.Queries.GetThemeSettings
{
    public sealed record GetThemeSettingsQuery
        : IRequest<Result<ThemeSettingsDto>>;
}
