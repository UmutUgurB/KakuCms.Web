using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Tags.Commands.UpdateTag
{
    public sealed record UpdateTagCommand(
        Guid Id,
        string Name,
        string Slug,
        string? Description
    ) : IRequest<Result>;
}
