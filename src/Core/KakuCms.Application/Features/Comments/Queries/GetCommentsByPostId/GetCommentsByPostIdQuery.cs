using KakuCms.Application.Common;
using KakuCms.Application.Features.Comments.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Comments.Queries.GetCommentsByPostId
{
    public sealed record GetCommentsByPostIdQuery(
        Guid PostId,
        bool OnlyApproved = true
    ) : IRequest<Result<List<CommentDto>>>;
}





