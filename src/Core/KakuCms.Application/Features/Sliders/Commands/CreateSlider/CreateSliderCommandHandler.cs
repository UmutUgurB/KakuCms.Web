using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using KakuCms.Domain.ValueObjects;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Commands.CreateSlider
{
    public sealed class CreateSliderCommandHandler
        : IRequestHandler<CreateSliderCommand, Result<Guid>>
    {
        private readonly ISliderRepository _sliderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateSliderCommandHandler(
            ISliderRepository sliderRepository,
            IUnitOfWork unitOfWork)
        {
            _sliderRepository = sliderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateSliderCommand request,
            CancellationToken cancellationToken)
        {
            var options = new SliderOptions(
                autoPlay: request.Options.AutoPlay,
                autoPlayIntervalMs: request.Options.AutoPlayIntervalMs,
                showArrows: request.Options.ShowArrows,
                showIndicators: request.Options.ShowIndicators);

            var slider = new Slider(
                name: request.Name,
                options: options);

            if (!request.IsActive)
                slider.Deactivate();

            await _sliderRepository.AddAsync(slider, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(slider.Id);
        }
    }
}
