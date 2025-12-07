using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Comments.Commands.DeleteComment
{
    public sealed record DeleteCommentCommand(Guid Id) : IRequest<Result>;
}





