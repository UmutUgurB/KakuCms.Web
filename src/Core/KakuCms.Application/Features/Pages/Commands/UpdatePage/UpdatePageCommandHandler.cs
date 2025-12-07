using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Pages.Commands.UpdatePage
{
    public sealed class UpdatePageCommandHandler
        : IRequestHandler<UpdatePageCommand, Result>
    {
        private readonly IPageRepository _pageRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePageCommandHandler(
            IPageRepository pageRepository,
            IUnitOfWork unitOfWork)
        {
            _pageRepository = pageRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpdatePageCommand request,
            CancellationToken cancellationToken)
        {
            var page = await _pageRepository
                .GetByIdAsync(request.Id, cancellationToken);

            if (page is null)
                return Result.Failure("Sayfa bulunamadı.");

            var slugExists = await _pageRepository
                .SlugExistsAsync(request.Slug, cancellationToken);

            if (slugExists && page.Slug != request.Slug)
                return Result.Failure("Bu slug başka bir sayfa tarafından kullanılıyor.");

            page.UpdateContent(request.Title, request.Slug, request.Content);
            page.UpdateSeo(request.SeoTitle, request.SeoDescription);
            page.UpdateHero(request.HeroTitle, request.HeroSubtitle);
            page.SetShowInMenu(request.ShowInMenu);


            typeof(Page)
                .GetProperty(nameof(Page.PageType))?
                .SetValue(page, request.PageType);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}

