using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Pages.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Pages.Queries.GetById
{
    public sealed class GetPageByIdQueryHandler
        : IRequestHandler<GetPageByIdQuery, Result<PageDto>>
    {
        private readonly IPageRepository _pageRepository;

        public GetPageByIdQueryHandler(IPageRepository pageRepository)
        {
            _pageRepository = pageRepository;
        }

        public async Task<Result<PageDto>> Handle(
            GetPageByIdQuery request,
            CancellationToken cancellationToken)
        {
            var page = await _pageRepository.GetByIdAsync(request.Id, cancellationToken);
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
