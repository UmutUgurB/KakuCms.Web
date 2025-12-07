using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Categories.Commands.UpdateCategory
{
    public sealed class UpdateCategoryCommandHandler
       : IRequestHandler<UpdateCategoryCommand, Result>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCategoryCommandHandler(
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpdateCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = await _categoryRepository
                .GetByIdAsync(request.Id, cancellationToken);

            if (category is null)
                return Result.Failure("Kategori bulunamadı.");

            var slugExists = await _categoryRepository
                .SlugExistsAsync(request.Slug, cancellationToken);

            if (slugExists && category.Slug != request.Slug)
                return Result.Failure("Bu slug başka bir kategori tarafından kullanılıyor.");

            category.Rename(request.Name, request.Slug);

            typeof(Domain.Entities.Content.Category)
                .GetProperty("ParentId")?
                .SetValue(category, request.ParentId);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
