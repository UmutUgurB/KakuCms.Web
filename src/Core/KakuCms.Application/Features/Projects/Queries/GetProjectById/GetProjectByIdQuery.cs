using KakuCms.Application.Common;
using KakuCms.Application.Features.Projects.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Projects.Queries.GetProjectById
{
    public sealed record GetProjectByIdQuery(Guid Id) : IRequest<Result<ProjectDto>>;
}





