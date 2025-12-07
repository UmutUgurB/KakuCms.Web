using KakuCms.Application.Common;
using KakuCms.Application.Features.Category.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Categories.Queries.GetAllCategories
{
    public sealed record GetCategoryTreeQuery
        : IRequest<Result<IReadOnlyList<CategoryTreeDto>>>;
}
