using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Projects.Commands.DeleteProject
{
    public sealed record DeleteProjectCommand(Guid Id) : IRequest<Result>;
}





