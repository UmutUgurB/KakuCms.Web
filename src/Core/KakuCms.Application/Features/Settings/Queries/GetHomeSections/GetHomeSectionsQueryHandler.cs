using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Settings.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Settings.Queries.GetHomeSections
{
    public sealed class GetHomeSectionsQueryHandler
        : IRequestHandler<GetHomeSectionsQuery, Result<IReadOnlyList<HomeSectionVisibilityDto>>>
    {
        private readonly IHomeSectionVisibilityRepository _repository;

        public GetHomeSectionsQueryHandler(IHomeSectionVisibilityRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<IReadOnlyList<HomeSectionVisibilityDto>>> Handle(
            GetHomeSectionsQuery request,
            CancellationToken cancellationToken)
        {
            var sections = await _repository.GetAllOrderedAsync(cancellationToken);

            var dtos = sections
                .Select(s => new HomeSectionVisibilityDto
                {
                    Id = s.Id,
                    Key = s.Key,
                    IsVisible = s.IsVisible,
                    Order = s.Order
                })
                .ToList()
                .AsReadOnly();

            return Result<IReadOnlyList<HomeSectionVisibilityDto>>.Success(dtos);
        }
    }
}
