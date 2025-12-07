using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Tags.Commands.CreateTag
{
    public sealed record CreateTagCommand(
        string Name,
        string Slug,
        string? Description
    ) : IRequest<Result<Guid>>;
}
