using KakuCms.Application.Common;
using KakuCms.Application.Features.Pages.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Pages.Queries.GetById
{
    public sealed record GetPageByIdQuery(Guid Id)
        : IRequest<Result<PageDto>>;
}
