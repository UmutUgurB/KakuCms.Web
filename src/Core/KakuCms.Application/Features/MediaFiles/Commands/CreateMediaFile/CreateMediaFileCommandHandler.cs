using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Media;
using MediatR;

namespace KakuCms.Application.Features.MediaFiles.Commands.CreateMediaFile
{
    public sealed class CreateMediaFileCommandHandler
        : IRequestHandler<CreateMediaFileCommand, Result<Guid>>
    {
        private readonly IMediaFileRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateMediaFileCommandHandler(
            IMediaFileRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateMediaFileCommand request,
            CancellationToken cancellationToken)
        {
            var media = new MediaFile(
    fileName: request.FileName,
    url: request.Url,
    type: request.MediaType,
    sizeBytes: request.SizeBytes,
    contentType: request.ContentType
);

            await _repository.AddAsync(media, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(media.Id);
        }
    }
}
