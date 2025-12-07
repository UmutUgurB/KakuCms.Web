namespace KakuCms.Application.Features.Category.Dtos
{
    public sealed class CategoryDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = null!;
        public string Slug { get; init; } = null!;
        public string? Description { get; init; }
        public Guid? ParentId { get; init; }
    }
}
