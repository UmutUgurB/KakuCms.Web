using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Sliders.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Queries.ListSliders
{
    public sealed class ListSlidersQueryHandler
        : IRequestHandler<ListSlidersQuery, Result<IReadOnlyList<SliderDto>>>
    {
        private readonly ISliderRepository _sliderRepository;

        public ListSlidersQueryHandler(ISliderRepository sliderRepository)
        {
            _sliderRepository = sliderRepository;
        }

        public async Task<Result<IReadOnlyList<SliderDto>>> Handle(
            ListSlidersQuery request,
            CancellationToken cancellationToken)
        {
            var sliders = await _sliderRepository
                .GetAllWithItemsAsync(cancellationToken);

            var dtos = sliders
                .Select(s => new SliderDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    IsActive = s.IsActive,
                    Options = new SliderOptionsDto
                    {
                        AutoPlay = s.Options.AutoPlay,
                        AutoPlayIntervalMs = s.Options.AutoPlayIntervalMs,
                        ShowArrows = s.Options.ShowArrows,
                        ShowIndicators = s.Options.ShowIndicators
                    },
                    Items = s.Items
                        .OrderBy(i => i.Order)
                        .Select(i => new SliderItemDto
                        {
                            Id = i.Id,
                            Title = i.Title,
                            SubTitle = i.SubTitle,
                            ButtonText = i.ButtonText,
                            ButtonUrl = i.ButtonUrl,
                            MediaFileId = i.MediaFileId,
                            Order = i.Order
                        })
                        .ToList()
                })
                .ToList()
                .AsReadOnly();

            return Result<IReadOnlyList<SliderDto>>.Success(dtos);
        }
    }
}
