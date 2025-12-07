using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Abstractions.Services;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.MenuItems.Commands.DeleteMenuItem
{
    public class DeleteMenuItemCommandHandler
        : IRequestHandler<DeleteMenuItemCommand, Result>
    {
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public DeleteMenuItemCommandHandler(
            IMenuItemRepository menuItemRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _menuItemRepository = menuItemRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result> Handle(
            DeleteMenuItemCommand request,
            CancellationToken cancellationToken)
        {
            var menuItem = await _menuItemRepository.GetByIdAsync(request.Id, cancellationToken);

            if (menuItem is null)
                return Result.Failure("Menu item not found.");

            menuItem.SoftDelete(_currentUserService.UserId ?? "system", DateTime.UtcNow);
            _menuItemRepository.Update(menuItem);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}


