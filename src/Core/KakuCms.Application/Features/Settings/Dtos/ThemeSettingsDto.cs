namespace KakuCms.Application.Features.Settings.Dtos
{
    public sealed class ThemeSettingsDto
    {
        public Guid Id { get; init; }
        public string PrimaryColor { get; init; } = null!;
        public string SecondaryColor { get; init; } = null!;
        public string BackgroundColor { get; init; } = null!;
        public string TextColor { get; init; } = null!;
    }
}
