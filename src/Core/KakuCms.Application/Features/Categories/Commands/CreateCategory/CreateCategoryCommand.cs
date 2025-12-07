using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Categories.Commands.CreateCategory
{
    public sealed record CreateCategoryCommand(
        string Name,
        string Slug,
        string? Description,
        Guid? ParentId
    ) : IRequest<Result<Guid>>;
}
