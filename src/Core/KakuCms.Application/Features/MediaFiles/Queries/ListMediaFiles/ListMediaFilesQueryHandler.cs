using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.MediaFiles.Dtos;
using MediatR;

namespace KakuCms.Application.Features.MediaFiles.Queries.ListMediaFiles
{
    public sealed class ListMediaFilesQueryHandler
       : IRequestHandler<ListMediaFilesQuery, Result<PaginatedList<MediaFileDto>>>
    {
        private readonly IMediaFileRepository _repository;

        public ListMediaFilesQueryHandler(IMediaFileRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<PaginatedList<MediaFileDto>>> Handle(
            ListMediaFilesQuery request,
            CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _repository
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            var dtos = items.Select(m => new MediaFileDto
            {
                Id = m.Id,
                FileName = m.FileName,
                Url = m.Url,
                ContentType = m.ContentType,
                AltText = m.AltText,
                Title = m.Title,
                SizeBytes = m.SizeBytes,
                MediaType = m.MediaType.ToString(),
                CreatedAt = m.CreatedAt
            }).ToList();

            var paged = new PaginatedList<MediaFileDto>(
                items: dtos,
                page: request.Page,
                pageSize: request.PageSize,
                totalCount: totalCount);

            return Result<PaginatedList<MediaFileDto>>.Success(paged);
        }
    }
}
