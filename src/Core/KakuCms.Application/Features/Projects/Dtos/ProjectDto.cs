namespace KakuCms.Application.Features.Projects.Dtos
{
    public sealed class ProjectDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = null!;
        public string Slug { get; init; } = null!;
        public string ShortDescription { get; init; } = null!;
        public string? FullDescription { get; init; }
        public DateTime? StartDate { get; init; }
        public DateTime? EndDate { get; init; }
        public Guid? CoverImageId { get; init; }
        public string? CoverImageUrl { get; init; }
        public bool IsFeatured { get; init; }
        public bool IsPublished { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}





