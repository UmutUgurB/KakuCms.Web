namespace KakuCms.Application.Features.Settings.Dtos
{
    public sealed class HomeSectionVisibilityDto
    {
        public Guid Id { get; init; }
        public string Key { get; init; } = null!;
        public bool IsVisible { get; init; }
        public int Order { get; init; }
    }
}
