using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.MediaFiles.Commands.UpdateMetadata
{
    public sealed class UpdateMediaMetadataCommandHandler
        : IRequestHandler<UpdateMediaMetadataCommand, Result>
    {
        private readonly IMediaFileRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMediaMetadataCommandHandler(
            IMediaFileRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateMediaMetadataCommand request, CancellationToken cancellationToken)
        {
            var media = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (media is null)
                return Result.Failure("Media not found.");

            media.UpdateMeta(request.AltText, request.Title);

            _repository.Update(media);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}

