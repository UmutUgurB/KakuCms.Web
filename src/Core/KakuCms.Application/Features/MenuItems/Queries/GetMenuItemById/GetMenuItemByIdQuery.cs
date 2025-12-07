using KakuCms.Application.Common;
using KakuCms.Application.Features.MenuItems.Dtos;
using MediatR;

namespace KakuCms.Application.Features.MenuItems.Queries.GetMenuItemById
{
    public sealed record GetMenuItemByIdQuery(Guid Id) : IRequest<Result<MenuItemDto>>;
}






