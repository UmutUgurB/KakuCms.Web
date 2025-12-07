using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Settings.Commands.UpsertThemeSettings
{
    public sealed record UpsertThemeSettingsCommand(
         string PrimaryColor,
         string SecondaryColor,
         string BackgroundColor,
         string TextColor
     ) : IRequest<Result>;
}
