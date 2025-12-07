using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.MenuItems.Commands.UpdateMenuItem
{
    public sealed record UpdateMenuItemCommand(
        Guid Id,
        string Title,
        string Url,
        int Order,
        bool IsActive,
        Guid? ParentId
    ) : IRequest<Result>;
}






