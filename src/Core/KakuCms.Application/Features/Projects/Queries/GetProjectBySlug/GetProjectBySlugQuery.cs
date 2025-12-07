using KakuCms.Application.Common;
using KakuCms.Application.Features.Projects.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Projects.Queries.GetProjectBySlug
{
    public sealed record GetProjectBySlugQuery(string Slug) : IRequest<Result<ProjectDto>>;
}





