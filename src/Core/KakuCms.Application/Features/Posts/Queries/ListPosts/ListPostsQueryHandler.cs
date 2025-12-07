using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Posts.Dtos;
using KakuCms.Application.Features.Posts.Queries.GetAllPosts;
using MediatR;

namespace KakuCms.Application.Features.Posts.Queries.ListPosts;

public sealed class ListPostsQueryHandler
    : IRequestHandler<ListPostsQuery, Result<PaginatedList<PostDto>>>
{
    private readonly IPostRepository _postRepository;

    public ListPostsQueryHandler(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }

    public async Task<Result<PaginatedList<PostDto>>> Handle(
        ListPostsQuery request,
        CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _postRepository.GetPagedAsync(
            request.Page,
            request.PageSize,
            request.Search,
            cancellationToken);

        var dtoList = items.Select(x => new PostDto
        {
            Id = x.Id,
            Title = x.Title,
            Slug = x.Slug,
            Summary = x.Summary,
            CreatedAt = x.CreatedAt,
            Categories = x.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug
                })
                .ToList(),
            Tags = x.Tags
                .Select(t => new TagDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Slug = t.Slug
                })
                .ToList()
        }).ToList();

        var paged = new PaginatedList<PostDto>(
            dtoList,
            request.Page,
            request.PageSize,
            totalCount);

        return Result<PaginatedList<PostDto>>.Success(paged);
    }
}
