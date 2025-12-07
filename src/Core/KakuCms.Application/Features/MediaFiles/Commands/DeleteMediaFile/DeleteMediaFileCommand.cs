using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.MediaFiles.Commands.DeleteMediaFile
{
    public sealed record DeleteMediaFileCommand(
        Guid Id,
        string DeletedBy
    ) : IRequest<Result>;
}
