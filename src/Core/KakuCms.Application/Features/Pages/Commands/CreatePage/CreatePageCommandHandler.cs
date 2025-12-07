using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;

namespace KakuCms.Application.Features.Pages.Commands.CreatePage
{
    public sealed class CreatePageCommandHandler
        : IRequestHandler<CreatePageCommand, Result<Guid>>
    {
        private readonly IPageRepository _pageRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePageCommandHandler(
            IPageRepository pageRepository,
            IUnitOfWork unitOfWork)
        {
            _pageRepository = pageRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreatePageCommand request,
            CancellationToken cancellationToken)
        {
            var slugExists = await _pageRepository
                .SlugExistsAsync(request.Slug, cancellationToken);

            if (slugExists)
                return Result<Guid>.Failure("Bu slug zaten bir sayfa tarafından kullanılıyor.");

            var page = new Page(
                title: request.Title,
                slug: request.Slug,
                content: request.Content,
                pageType: request.PageType);

            page.UpdateSeo(request.SeoTitle, request.SeoDescription);
            page.UpdateHero(request.HeroTitle, request.HeroSubtitle);
            page.SetShowInMenu(request.ShowInMenu);

            if (request.Publish)
                page.Publish(DateTime.UtcNow);

            await _pageRepository.AddAsync(page, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(page.Id);
        }
    }
}
