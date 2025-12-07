namespace KakuCms.Application.Features.Sliders.Dtos
{
    public sealed class SliderItemDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = null!;
        public string? SubTitle { get; init; }
        public string? ButtonText { get; init; }
        public string? ButtonUrl { get; init; }
        public Guid? MediaFileId { get; init; }
        public int Order { get; init; }
    }
}
