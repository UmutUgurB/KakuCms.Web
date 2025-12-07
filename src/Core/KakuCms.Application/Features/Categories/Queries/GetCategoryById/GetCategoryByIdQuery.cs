using KakuCms.Application.Common;
using KakuCms.Application.Features.Category.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Categories.Queries.GetCategoryById
{
    public sealed record GetCategoryByIdQuery(Guid Id)
        : IRequest<Result<CategoryDto>>;
}
