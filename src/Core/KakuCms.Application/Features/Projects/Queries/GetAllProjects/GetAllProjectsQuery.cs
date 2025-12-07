using KakuCms.Application.Common;
using KakuCms.Application.Features.Projects.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Projects.Queries.GetAllProjects
{
    public sealed record GetAllProjectsQuery(
        int PageNumber = 1,
        int PageSize = 10,
        bool? IsPublished = null,
        bool? IsFeatured = null
    ) : IRequest<Result<PagedResult<ProjectDto>>>;
}





