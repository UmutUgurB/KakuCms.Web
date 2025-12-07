namespace KakuCms.Application.Features.MediaFiles.Dtos
{
    public sealed class MediaFileDto
    {
        public Guid Id { get; init; }
        public string FileName { get; init; } = null!;
        public string Url { get; init; } = null!;
        public string ContentType { get; init; } = null!;
        public string? AltText { get; init; }
        public string? Title { get; init; }
        public long SizeBytes { get; init; }
        public string MediaType { get; init; } = null!;
        public DateTime CreatedAt { get; init; }
    }
}
