namespace KakuCms.Application.Features.Settings.Dtos
{
    public sealed class AdsSettingsDto
    {
        public Guid Id { get; init; }
        public bool IsGoogleAdsEnabled { get; init; }
        public string? GoogleAdsClientId { get; init; }
        public string? GoogleAdsScript { get; init; }
    }
}
