namespace KakuCms.Application.Features.Sliders.Dtos
{
    public sealed class SliderDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = null!;
        public bool IsActive { get; init; }

        public SliderOptionsDto Options { get; init; } = null!;
        public IReadOnlyList<SliderItemDto> Items { get; init; } = Array.Empty<SliderItemDto>();
    }
}
