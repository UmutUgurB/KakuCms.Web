using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;

namespace KakuCms.Application.Features.MenuItems.Commands.CreateMenuItem
{
    public class CreateMenuItemCommandHandler
        : IRequestHandler<CreateMenuItemCommand, Result<Guid>>
    {
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateMenuItemCommandHandler(
            IMenuItemRepository menuItemRepository,
            IUnitOfWork unitOfWork)
        {
            _menuItemRepository = menuItemRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateMenuItemCommand request,
            CancellationToken cancellationToken)
        {
            var menuItem = new MenuItem(
                title: request.Title,
                url: request.Url,
                order: request.Order,
                parentId: request.ParentId
            );

            await _menuItemRepository.AddAsync(menuItem, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(menuItem.Id);
        }
    }
}


