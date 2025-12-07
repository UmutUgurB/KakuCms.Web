using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Pages.Commands.PublishPage
{
    public sealed class PublishPageCommandHandler
        : IRequestHandler<PublishPageCommand, Result>
    {
        private readonly IPageRepository _pageRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PublishPageCommandHandler(
            IPageRepository pageRepository,
            IUnitOfWork unitOfWork)
        {
            _pageRepository = pageRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            PublishPageCommand request,
            CancellationToken cancellationToken)
        {
            var page = await _pageRepository.GetByIdAsync(request.Id, cancellationToken);
            if (page is null)
                return Result.Failure("Sayfa bulunamadı.");

            page.Publish(DateTime.UtcNow);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
