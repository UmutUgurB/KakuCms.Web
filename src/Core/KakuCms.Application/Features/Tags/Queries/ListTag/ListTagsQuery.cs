using KakuCms.Application.Common;
using KakuCms.Application.Features.Tags.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Tags.Queries.ListTag
{
    public sealed record ListTagsQuery
        : IRequest<Result<IReadOnlyList<TagDto>>>;
}
