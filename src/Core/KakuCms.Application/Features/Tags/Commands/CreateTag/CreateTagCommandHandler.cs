using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;

namespace KakuCms.Application.Features.Tags.Commands.CreateTag
{
    public sealed class CreateTagCommandHandler
        : IRequestHandler<CreateTagCommand, Result<Guid>>
    {
        private readonly ITagRepository _tagRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateTagCommandHandler(
            ITagRepository tagRepository,
            IUnitOfWork unitOfWork)
        {
            _tagRepository = tagRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateTagCommand request,
            CancellationToken cancellationToken)
        {
            var slugExists = await _tagRepository
                .SlugExistsAsync(request.Slug, cancellationToken);

            if (slugExists)
                return Result<Guid>.Failure("Bu slug zaten kullanılıyor.");

            var tag = new Tag(
                name: request.Name,
                slug: request.Slug);

            await _tagRepository.AddAsync(tag, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(tag.Id);
        }
    }
}
