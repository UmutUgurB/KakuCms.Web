using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;

namespace KakuCms.Application.Features.MenuItems.Commands.UpdateMenuItem
{
    public class UpdateMenuItemCommandHandler
        : IRequestHandler<UpdateMenuItemCommand, Result>
    {
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMenuItemCommandHandler(
            IMenuItemRepository menuItemRepository,
            IUnitOfWork unitOfWork)
        {
            _menuItemRepository = menuItemRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpdateMenuItemCommand request,
            CancellationToken cancellationToken)
        {
            var menuItem = await _menuItemRepository.GetByIdAsync(request.Id, cancellationToken);

            if (menuItem is null)
                return Result.Failure("Menu item not found.");

            typeof(MenuItem).GetProperty(nameof(MenuItem.Title))?.SetValue(menuItem, request.Title);
            typeof(MenuItem).GetProperty(nameof(MenuItem.Url))?.SetValue(menuItem, request.Url);
            typeof(MenuItem).GetProperty(nameof(MenuItem.ParentId))?.SetValue(menuItem, request.ParentId);

            menuItem.Reorder(request.Order);
            menuItem.SetActive(request.IsActive);

            _menuItemRepository.Update(menuItem);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}

