using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Comments.Commands.ApproveComment
{
    public sealed record ApproveCommentCommand(Guid Id) : IRequest<Result>;
}





