using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using MediatR;


namespace KakuCms.Application.Features.Categories.Commands.CreateCategory
{
    public sealed class CreateCategoryCommandHandler
       : IRequestHandler<CreateCategoryCommand, Result<Guid>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCategoryCommandHandler(
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var slugExists = await _categoryRepository
                .SlugExistsAsync(request.Slug, cancellationToken);

            if (slugExists)
                return Result<Guid>.Failure("Bu slug zaten kullanılıyor.");

            var category = new Domain.Entities.Content.Category(
                name: request.Name,
                slug: request.Slug,
                description: request.Description,
                parentId: request.ParentId);

            await _categoryRepository.AddAsync(category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(category.Id);
        }
    }
}
