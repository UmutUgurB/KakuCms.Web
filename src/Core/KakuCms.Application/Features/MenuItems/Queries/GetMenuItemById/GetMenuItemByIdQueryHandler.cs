using AutoMapper;
using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.MenuItems.Dtos;
using MediatR;

namespace KakuCms.Application.Features.MenuItems.Queries.GetMenuItemById
{
    public class GetMenuItemByIdQueryHandler
        : IRequestHandler<GetMenuItemByIdQuery, Result<MenuItemDto>>
    {
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly IMapper _mapper;

        public GetMenuItemByIdQueryHandler(
            IMenuItemRepository menuItemRepository,
            IMapper mapper)
        {
            _menuItemRepository = menuItemRepository;
            _mapper = mapper;
        }

        public async Task<Result<MenuItemDto>> Handle(
            GetMenuItemByIdQuery request,
            CancellationToken cancellationToken)
        {
            var menuItem = await _menuItemRepository.GetByIdWithChildrenAsync(request.Id, cancellationToken);

            if (menuItem is null)
                return Result<MenuItemDto>.Failure("Menu item not found.");

            return Result<MenuItemDto>.Success(_mapper.Map<MenuItemDto>(menuItem));
        }
    }
}


