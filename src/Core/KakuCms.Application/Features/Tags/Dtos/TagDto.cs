namespace KakuCms.Application.Features.Tags.Dtos
{
    public sealed class TagDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = null!;
        public string Slug { get; init; } = null!;
        public string? Description { get; init; }
    }
}
