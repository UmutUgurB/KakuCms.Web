using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.ValueObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Sliders.Commands.UpdateSlider
{
    public sealed class UpdateSliderCommandHandler
        : IRequestHandler<UpdateSliderCommand, Result>
    {
        private readonly ISliderRepository _sliderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSliderCommandHandler(
            ISliderRepository sliderRepository,
            IUnitOfWork unitOfWork)
        {
            _sliderRepository = sliderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpdateSliderCommand request,
            CancellationToken cancellationToken)
        {
            var slider = await _sliderRepository
                .GetByIdWithItemsAsync(request.Id, cancellationToken);

            if (slider is null)
                return Result.Failure("Slider bulunamadı.");

            slider.Rename(request.Name);

            var options = new SliderOptions(
                autoPlay: request.Options.AutoPlay,
                autoPlayIntervalMs: request.Options.AutoPlayIntervalMs,
                showArrows: request.Options.ShowArrows,
                showIndicators: request.Options.ShowIndicators);

            slider.UpdateOptions(options);

            if (request.IsActive) slider.Activate();
            else slider.Deactivate();

            _sliderRepository.Update(slider);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
