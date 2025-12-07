using AutoMapper;
using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.MenuItems.Dtos;
using MediatR;

namespace KakuCms.Application.Features.MenuItems.Queries.GetAllMenuItems
{
    public class GetAllMenuItemsQueryHandler
        : IRequestHandler<GetAllMenuItemsQuery, Result<List<MenuItemDto>>>
    {
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly IMapper _mapper;

        public GetAllMenuItemsQueryHandler(
            IMenuItemRepository menuItemRepository,
            IMapper mapper)
        {
            _menuItemRepository = menuItemRepository;
            _mapper = mapper;
        }

        public async Task<Result<List<MenuItemDto>>> Handle(
            GetAllMenuItemsQuery request,
            CancellationToken cancellationToken)
        {
            var menuItems = await _menuItemRepository.GetTreeAsync(cancellationToken);
            return Result<List<MenuItemDto>>.Success(_mapper.Map<List<MenuItemDto>>(menuItems));
        }
    }
}


