using KakuCms.Application.Common;
using KakuCms.Domain.Enums;
using MediatR;

namespace KakuCms.Application.Features.MediaFiles.Commands.CreateMediaFile
{
    public sealed record CreateMediaFileCommand(
        string FileName,
        string Url,
        MediaType MediaType,
        long SizeBytes,
        string ContentType
    ) : IRequest<Result<Guid>>;
}
