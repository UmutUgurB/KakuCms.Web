using KakuCms.Domain.Common;

namespace KakuCms.Domain.Entities.Settings
{
    public class ContactSettings : AuditableEntity, IAggregateRoot
    {
        private ContactSettings() { }

        public ContactSettings(
            string email,
            string? phone,
            string? address,
            string? workingHours)
        {
            Id = Guid.NewGuid();
            Email = email;
            Phone = phone;
            Address = address;
            WorkingHours = workingHours;
        }

        public string Email { get; private set; } = null!;
        public string? Phone { get; private set; }
        public string? Address { get; private set; }
        public string? WorkingHours { get; private set; }
        public string? GoogleMapsUrl { get; private set; }
        public string? FacebookUrl { get; private set; }
        public string? TwitterUrl { get; private set; }
        public string? InstagramUrl { get; private set; }
        public string? LinkedInUrl { get; private set; }
        public string? YouTubeUrl { get; private set; }
        public bool ShowContactForm { get; private set; } = true;

        public void UpdateContactInfo(
            string email,
            string? phone,
            string? address,
            string? workingHours)
        {
            Email = email;
            Phone = phone;
            Address = address;
            WorkingHours = workingHours;
        }

        public void UpdateSocialMedia(
            string? facebook,
            string? twitter,
            string? instagram,
            string? linkedin,
            string? youtube)
        {
            FacebookUrl = facebook;
            TwitterUrl = twitter;
            InstagramUrl = instagram;
            LinkedInUrl = linkedin;
            YouTubeUrl = youtube;
        }

        public void SetGoogleMaps(string? url) => GoogleMapsUrl = url;
        public void SetContactFormVisibility(bool show) => ShowContactForm = show;
    }
}






