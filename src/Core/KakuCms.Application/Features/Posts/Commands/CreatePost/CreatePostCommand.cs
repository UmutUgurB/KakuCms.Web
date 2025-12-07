using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Posts.Commands.CreatePost
{
    public sealed record CreatePostCommand(string Title,string Slug,string Content,string? Summary,Guid AuthorId,List<Guid>? CategoryIds,List<Guid>? TagIds) : IRequest<Result<Guid>>;
}
