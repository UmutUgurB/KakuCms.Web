using KakuCms.Domain.Entities.Media;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface IMediaFileRepository : IGenericRepository<MediaFile>
    {
        Task<(IReadOnlyList<MediaFile> Items, int TotalCount)>
            GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    }
}
