using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Pages.Commands.DeletePage
{
    public sealed class DeletePageCommandHandler
        : IRequestHandler<DeletePageCommand, Result>
    {
        private readonly IPageRepository _pageRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeletePageCommandHandler(
            IPageRepository pageRepository,
            IUnitOfWork unitOfWork)
        {
            _pageRepository = pageRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            DeletePageCommand request,
            CancellationToken cancellationToken)
        {
            var page = await _pageRepository.GetByIdAsync(request.Id, cancellationToken);

            if (page is null)
                return Result.Failure("Sayfa bulunamadı.");

            page.SoftDelete(request.DeletedBy, DateTime.UtcNow);

            _pageRepository.Update(page);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
