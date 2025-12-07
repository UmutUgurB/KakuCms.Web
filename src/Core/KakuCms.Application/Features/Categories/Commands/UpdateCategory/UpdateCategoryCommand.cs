using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Categories.Commands.UpdateCategory
{
    public sealed record UpdateCategoryCommand(
       Guid Id,
       string Name,
       string Slug,
       string? Description,
       Guid? ParentId
   ) : IRequest<Result>;
}
