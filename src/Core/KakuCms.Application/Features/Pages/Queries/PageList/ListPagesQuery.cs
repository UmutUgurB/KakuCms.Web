using KakuCms.Application.Common;
using KakuCms.Application.Features.Pages.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Pages.Queries.PageList
{
    public sealed record ListPagesQuery
        : IRequest<Result<IReadOnlyList<PageDto>>>;
}
