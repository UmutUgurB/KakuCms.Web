using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Category.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Categories.Queries.GetAllCategories
{
    public sealed class GetCategoryTreeQueryHandler
        : IRequestHandler<GetCategoryTreeQuery, Result<IReadOnlyList<CategoryTreeDto>>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryTreeQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<IReadOnlyList<CategoryTreeDto>>> Handle(
            GetCategoryTreeQuery request,
            CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository
                .GetAllWithChildrenAsync(cancellationToken);

            var dict = categories.ToDictionary(
                c => c.Id,
                c => new CategoryTreeDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    Description = c.Description,
                    ParentId = c.ParentId
                });

            foreach (var cat in categories)
            {
                if (cat.ParentId is not null &&
                    dict.TryGetValue(cat.ParentId.Value, out var parentDto))
                {
                    parentDto.Children.Add(dict[cat.Id]);
                }
            }

            var roots = dict.Values
                .Where(c => c.ParentId == null)
                .ToList();

            return Result<IReadOnlyList<CategoryTreeDto>>.Success(roots);
        }
    }
}
