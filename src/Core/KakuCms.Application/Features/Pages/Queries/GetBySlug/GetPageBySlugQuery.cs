using KakuCms.Application.Common;
using KakuCms.Application.Features.Pages.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Pages.Queries.GetBySlug
{
    public sealed record GetPageBySlugQuery(string Slug)
     : IRequest<Result<PageDto>>;
}
