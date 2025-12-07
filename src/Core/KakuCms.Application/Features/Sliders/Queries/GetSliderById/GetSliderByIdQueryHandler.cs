using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Sliders.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Queries.GetSliderById
{
    public sealed class GetSliderByIdQueryHandler
        : IRequestHandler<GetSliderByIdQuery, Result<SliderDto>>
    {
        private readonly ISliderRepository _sliderRepository;

        public GetSliderByIdQueryHandler(ISliderRepository sliderRepository)
        {
            _sliderRepository = sliderRepository;
        }

        public async Task<Result<SliderDto>> Handle(
            GetSliderByIdQuery request,
            CancellationToken cancellationToken)
        {
            var slider = await _sliderRepository
                .GetByIdWithItemsAsync(request.Id, cancellationToken);

            if (slider is null)
                return Result<SliderDto>.Failure("Slider bulunamadı.");

            var dto = new SliderDto
            {
                Id = slider.Id,
                Name = slider.Name,
                IsActive = slider.IsActive,
                Options = new SliderOptionsDto
                {
                    AutoPlay = slider.Options.AutoPlay,
                    AutoPlayIntervalMs = slider.Options.AutoPlayIntervalMs,
                    ShowArrows = slider.Options.ShowArrows,
                    ShowIndicators = slider.Options.ShowIndicators
                },
                Items = slider.Items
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
            };

            return Result<SliderDto>.Success(dto);
        }
    }
}
