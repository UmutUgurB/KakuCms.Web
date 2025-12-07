using KakuCms.Application.Common;
using KakuCms.Application.Features.Posts.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Posts.Queries.GetAllPosts
{
    public sealed record ListPostsQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null
) : IRequest<Result<PaginatedList<PostDto>>>;
}
