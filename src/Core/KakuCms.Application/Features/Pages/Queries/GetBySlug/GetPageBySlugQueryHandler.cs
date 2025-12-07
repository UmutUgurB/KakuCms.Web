using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Pages.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Pages.Queries.GetBySlug
{
    public sealed class GetPageBySlugQueryHandler
        : IRequestHandler<GetPageBySlugQuery, Result<PageDto>>
    {
        private readonly IPageRepository _pageRepository;

        public GetPageBySlugQueryHandler(IPageRepository pageRepository)
        {
            _pageRepository = pageRepository;
        }

        public async Task<Result<PageDto>> Handle(
            GetPageBySlugQuery request,
            CancellationToken cancellationToken)
        {
            var page = await _pageRepository.GetBySlugAsync(request.Slug, cancellationToken);
            if (page is null)
                return Result<PageDto>.Failure("Sayfa bulunamadı.");

            var dto = new PageDto
            {
                Id = page.Id,
                Title = page.Title,
                Slug = page.Slug,
                Content = page.Content,
                PageType = page.PageType,
                SeoTitle = page.SeoTitle,
                SeoDescription = page.SeoDescription,
                HeroTitle = page.HeroTitle,
                HeroSubtitle = page.HeroSubtitle,
                Status = page.Status,
                PublishedAt = page.PublishedAt
            };

            return Result<PageDto>.Success(dto);
        }
    }
}
