using KakuCms.Application.Common;
using KakuCms.Application.Features.Posts.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Posts.Queries.GetPostById
{
    public sealed record GetPostByIdQuery(Guid Id)
        : IRequest<Result<PostDto>>;
}
