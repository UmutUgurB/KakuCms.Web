using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Commands.AddSliderItem
{
    public sealed class AddSliderItemCommandHandler
       : IRequestHandler<AddSliderItemCommand, Result<Guid>>
    {
        private readonly ISliderRepository _sliderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AddSliderItemCommandHandler(
            ISliderRepository sliderRepository,
            IUnitOfWork unitOfWork)
        {
            _sliderRepository = sliderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            AddSliderItemCommand request,
            CancellationToken cancellationToken)
        {
            var slider = await _sliderRepository
                .GetByIdWithItemsAsync(request.SliderId, cancellationToken);

            if (slider is null)
                return Result<Guid>.Failure("Slider bulunamadı.");

            var item = slider.AddItem(
                title: request.Title,
                subTitle: request.SubTitle,
                buttonText: request.ButtonText,
                buttonUrl: request.ButtonUrl,
                mediaFileId: request.MediaFileId,
                order: request.Order);

            _sliderRepository.Update(slider);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(item.Id);
        }
    }
}
