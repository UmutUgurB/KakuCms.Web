using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Posts.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Posts.Queries.GetPostById
{
    public sealed class GetPostByIdQueryHandler
       : IRequestHandler<GetPostByIdQuery, Result<PostDto>>
    {
        private readonly IPostRepository _postRepository;

        public GetPostByIdQueryHandler(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public async Task<Result<PostDto>> Handle(
            GetPostByIdQuery request,
            CancellationToken cancellationToken)
        {
            var post = await _postRepository.GetByIdWithIncludesAsync(
                request.Id,
                cancellationToken);

            if (post is null)
                return Result<PostDto>.Failure("Post bulunamadı.");

            var dto = new PostDto
            {
                Id = post.Id,
                Title = post.Title,
                Slug = post.Slug,
                Summary = post.Summary,
                CreatedAt = post.CreatedAt,
                Categories = post.Categories
                    .Select(c => new CategoryDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Slug = c.Slug
                    })
                    .ToList(),
                Tags = post.Tags
                    .Select(t => new TagDto
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Slug = t.Slug
                    })
                    .ToList()
            };

            return Result<PostDto>.Success(dto);
        }
    }
}