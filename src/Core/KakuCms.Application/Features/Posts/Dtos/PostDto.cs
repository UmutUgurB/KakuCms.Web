namespace KakuCms.Application.Features.Posts.Dtos
{
    public sealed class PostDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = null!;
        public string Slug { get; init; } = null!;
        public string? Summary { get; init; }
        public DateTime CreatedAt { get; init; }

        public IReadOnlyList<CategoryDto> Categories { get; init; } = Array.Empty<CategoryDto>();
        public IReadOnlyList<TagDto> Tags { get; init; } = Array.Empty<TagDto>();
    }
}
