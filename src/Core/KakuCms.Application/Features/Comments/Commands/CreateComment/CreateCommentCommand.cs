using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Comments.Commands.CreateComment
{
    public sealed record CreateCommentCommand(
        string Content,
        string AuthorName,
        string? AuthorEmail,
        string? AuthorWebsite,
        Guid? PostId,
        Guid? PageId,
        Guid? ParentId,
        string? IpAddress,
        string? UserAgent
    ) : IRequest<Result<Guid>>;
}





