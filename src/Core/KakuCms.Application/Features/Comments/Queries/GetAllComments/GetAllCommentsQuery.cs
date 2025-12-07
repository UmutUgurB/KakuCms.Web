using KakuCms.Application.Common;
using KakuCms.Application.Features.Comments.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Comments.Queries.GetAllComments
{
    public sealed record GetAllCommentsQuery(
        int PageNumber = 1,
        int PageSize = 10,
        bool? IsApproved = null,
        Guid? PostId = null,
        Guid? PageId = null
    ) : IRequest<Result<PagedResult<CommentDto>>>;
}





