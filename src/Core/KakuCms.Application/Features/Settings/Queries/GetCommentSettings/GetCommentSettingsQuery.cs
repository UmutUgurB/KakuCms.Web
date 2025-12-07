using KakuCms.Application.Common;
using KakuCms.Application.Features.Settings.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Settings.Queries.GetCommentSettings
{
    public sealed record GetCommentSettingsQuery : IRequest<Result<CommentSettingsDto>>;
}






