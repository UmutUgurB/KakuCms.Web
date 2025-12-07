using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Commands.DeleteSlider
{
    public sealed class DeleteSliderCommandHandler
        : IRequestHandler<DeleteSliderCommand, Result>
    {
        private readonly ISliderRepository _sliderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteSliderCommandHandler(
            ISliderRepository sliderRepository,
            IUnitOfWork unitOfWork)
        {
            _sliderRepository = sliderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            DeleteSliderCommand request,
            CancellationToken cancellationToken)
        {
            var slider = await _sliderRepository
                .GetByIdWithItemsAsync(request.Id, cancellationToken);

            if (slider is null)
                return Result.Failure("Slider bulunamadı.");

            slider.SoftDelete(request.DeletedBy, DateTime.UtcNow);

            _sliderRepository.Update(slider);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
