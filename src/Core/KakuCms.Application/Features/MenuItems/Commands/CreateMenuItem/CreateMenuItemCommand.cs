using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.MenuItems.Commands.CreateMenuItem
{
    public sealed record CreateMenuItemCommand(
        string Title,
        string Url,
        int Order,
        Guid? ParentId
    ) : IRequest<Result<Guid>>;
}






