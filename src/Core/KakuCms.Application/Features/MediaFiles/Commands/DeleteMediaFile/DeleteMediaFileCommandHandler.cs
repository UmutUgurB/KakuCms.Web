using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.MediaFiles.Commands.DeleteMediaFile
{
    public sealed class DeleteMediaFileCommandHandler
       : IRequestHandler<DeleteMediaFileCommand, Result>
    {
        private readonly IMediaFileRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteMediaFileCommandHandler(
            IMediaFileRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            DeleteMediaFileCommand request,
            CancellationToken cancellationToken)
        {
            var media = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (media is null)
                return Result.Failure("Media dosyası bulunamadı.");

            media.SoftDelete(request.DeletedBy, DateTime.UtcNow);

            _repository.Update(media);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
