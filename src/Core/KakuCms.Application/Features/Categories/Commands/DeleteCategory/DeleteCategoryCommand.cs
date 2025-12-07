using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Categories.Commands.DeleteCategory
{
    public sealed record DeleteCategoryCommand(
        Guid Id,
        string DeletedBy
    ) : IRequest<Result>;
}
