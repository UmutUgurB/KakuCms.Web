using KakuCms.Application.Common;
using KakuCms.Application.Features.MediaFiles.Dtos;
using MediatR;

namespace KakuCms.Application.Features.MediaFiles.Queries.ListMediaFiles
{
    public sealed record ListMediaFilesQuery(
        int Page = 1,
        int PageSize = 20
    ) : IRequest<Result<PaginatedList<MediaFileDto>>>;
}
