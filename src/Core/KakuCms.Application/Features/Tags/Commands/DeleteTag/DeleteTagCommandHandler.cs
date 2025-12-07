using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Tags.Commands.DeleteTag
{
    public sealed class DeleteTagCommandHandler
        : IRequestHandler<DeleteTagCommand, Result>
    {
        private readonly ITagRepository _tagRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTagCommandHandler(
            ITagRepository tagRepository,
            IUnitOfWork unitOfWork)
        {
            _tagRepository = tagRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            DeleteTagCommand request,
            CancellationToken cancellationToken)
        {
            var tag = await _tagRepository
                .GetByIdAsync(request.Id, cancellationToken);

            if (tag is null)
                return Result.Failure("Etiket bulunamadı.");

            tag.SoftDelete(request.DeletedBy, DateTime.UtcNow);

            _tagRepository.Update(tag);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
