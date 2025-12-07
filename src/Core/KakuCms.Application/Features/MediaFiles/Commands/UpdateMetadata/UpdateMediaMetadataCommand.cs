using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.MediaFiles.Commands.UpdateMetadata
{
    public sealed record UpdateMediaMetadataCommand(
        Guid Id,
        string? AltText,
        string? Title
    ) : IRequest<Result>;
}
