namespace KakuCms.Application.Features.Settings.Dtos
{
    public class ContactSettingsDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? WorkingHours { get; set; }
        public string? GoogleMapsUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? YouTubeUrl { get; set; }
        public bool ShowContactForm { get; set; }
    }
}






