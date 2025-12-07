using KakuCms.Application.Common;
using KakuCms.Application.Features.Tags.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Tags.Queries.GetTagById
{
    public sealed record GetTagByIdQuery(Guid Id)
        : IRequest<Result<TagDto>>;
}
