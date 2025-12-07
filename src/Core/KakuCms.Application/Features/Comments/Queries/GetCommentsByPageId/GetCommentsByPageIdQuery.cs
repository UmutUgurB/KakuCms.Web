using KakuCms.Application.Common;
using KakuCms.Application.Features.Comments.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Comments.Queries.GetCommentsByPageId
{
    public sealed record GetCommentsByPageIdQuery(
        Guid PageId,
        bool OnlyApproved = true
    ) : IRequest<Result<List<CommentDto>>>;
}





