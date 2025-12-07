using KakuCms.Application.Common;
using KakuCms.Application.Features.MenuItems.Dtos;
using MediatR;

namespace KakuCms.Application.Features.MenuItems.Queries.GetAllMenuItems
{
    public sealed record GetAllMenuItemsQuery() : IRequest<Result<List<MenuItemDto>>>;
}






