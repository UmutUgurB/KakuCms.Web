using KakuCms.Domain.Common;
using KakuCms.Domain.Enums;
using KakuCms.Domain.ValueObjects;

namespace KakuCms.Domain.Entities.Settings
{
    public class AdsSettings : AuditableEntity, IAggregateRoot
    {
        private readonly List<ScriptSnippet> _scripts = new();

        private AdsSettings() { }

        public AdsSettings(bool isGoogleAdsEnabled, string? googleClientId, string? googleAdsScript)
        {
            Id = Guid.NewGuid();
            IsGoogleAdsEnabled = isGoogleAdsEnabled;
            GoogleAdsClientId = googleClientId;

            if (!string.IsNullOrWhiteSpace(googleAdsScript))
            {
                var snippet = new ScriptSnippet(
                    key: "google_ads_global",
                    content: googleAdsScript,
                    location: ScriptLocation.Head,
                    isEnabled: isGoogleAdsEnabled
                );
                _scripts.Add(snippet);
            }
        }

        public bool IsGoogleAdsEnabled { get; private set; }
        public string? GoogleAdsClientId { get; private set; }

        public IReadOnlyCollection<ScriptSnippet> Scripts => _scripts.AsReadOnly();

        public void ConfigureGoogleAds(bool enabled, string? clientId, string? scriptContent)
        {
            IsGoogleAdsEnabled = enabled;
            GoogleAdsClientId = clientId;

            var existing = _scripts.FirstOrDefault(s => s.Key == "google_ads_global");
            if (existing is not null)
                _scripts.Remove(existing);

            if (!string.IsNullOrWhiteSpace(scriptContent))
            {
                _scripts.Add(new ScriptSnippet(
                    key: "google_ads_global",
                    content: scriptContent,
                    location: ScriptLocation.Head,
                    isEnabled: enabled
                ));
            }
        }
    }
}
