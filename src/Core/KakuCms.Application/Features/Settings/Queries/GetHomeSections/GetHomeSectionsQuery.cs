using KakuCms.Application.Common;
using KakuCms.Application.Features.Settings.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Settings.Queries.GetHomeSections
{
    public sealed record GetHomeSectionsQuery
        : IRequest<Result<IReadOnlyList<HomeSectionVisibilityDto>>>;
}
