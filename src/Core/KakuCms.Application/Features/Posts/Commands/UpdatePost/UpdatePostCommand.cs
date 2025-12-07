using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Posts.Commands.UpdatePost
{
    public sealed record UpdatePostCommand(
        Guid Id,
        string Title,
        string Slug,
        string Content,
        string? Summary,
        List<Guid>? CategoryIds,
        List<Guid>? TagIds
    ) : IRequest<Result>;
}
