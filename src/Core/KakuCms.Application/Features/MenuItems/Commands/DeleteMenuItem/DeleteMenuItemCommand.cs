using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.MenuItems.Commands.DeleteMenuItem
{
    public sealed record DeleteMenuItemCommand(Guid Id) : IRequest<Result>;
}






