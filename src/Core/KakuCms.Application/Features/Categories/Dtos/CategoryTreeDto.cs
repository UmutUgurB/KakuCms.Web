namespace KakuCms.Application.Features.Category.Dtos
{
    public sealed class CategoryTreeDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = null!;
        public string Slug { get; init; } = null!;
        public string? Description { get; init; }

        public Guid? ParentId { get; init; }

        public List<CategoryTreeDto> Children { get; init; } = new();
    }
}
