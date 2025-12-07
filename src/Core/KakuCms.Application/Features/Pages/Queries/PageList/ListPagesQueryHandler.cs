using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Pages.Dtos;
using KakuCms.Domain.Entities.Content;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Pages.Queries.PageList
{
    public sealed class ListPagesQueryHandler
       : IRequestHandler<ListPagesQuery, Result<IReadOnlyList<PageDto>>>
    {
        private readonly IGenericRepository<Page> _pageRepository;

        public ListPagesQueryHandler(IGenericRepository<Page> pageRepository)
        {
            _pageRepository = pageRepository;
        }

        public async Task<Result<IReadOnlyList<PageDto>>> Handle(
            ListPagesQuery request,
            CancellationToken cancellationToken)
        {
            var pages = await _pageRepository.ListAsync(null, cancellationToken);

            var dtos = pages
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PageDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Slug = p.Slug,
                    Content = p.Content,
                    PageType = p.PageType,
                    SeoTitle = p.SeoTitle,
                    SeoDescription = p.SeoDescription,
                    HeroTitle = p.HeroTitle,
                    HeroSubtitle = p.HeroSubtitle,
                    Status = p.Status,
                    PublishedAt = p.PublishedAt
                })
                .ToList()
                .AsReadOnly();

            return Result<IReadOnlyList<PageDto>>.Success(dtos);
        }
    }
}
