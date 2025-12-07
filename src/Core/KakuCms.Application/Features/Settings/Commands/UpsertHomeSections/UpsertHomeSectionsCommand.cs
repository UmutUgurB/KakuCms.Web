using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Settings.Commands.UpsertHomeSections
{
    public sealed record HomeSectionItem(
       string Key,
       bool IsVisible,
       int Order
   );

    public sealed record UpsertHomeSectionsCommand(
        IReadOnlyList<HomeSectionItem> Sections
    ) : IRequest<Result>;
}
