using KakuCms.Domain.Entities.Content;

namespace KakuCms.Application.Abstractions.Persistence
{
    public interface ISliderRepository : IGenericRepository<Slider>
    {
        Task<Slider?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Slider>> GetAllWithItemsAsync(CancellationToken cancellationToken = default);
    }
}
