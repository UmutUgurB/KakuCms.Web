using KakuCms.Domain.Common;
using KakuCms.Domain.ValueObjects;


namespace KakuCms.Domain.Entities.Settings
{
    public class ThemeSettings : AuditableEntity, IAggregateRoot
    {
        private ThemeSettings() { }

        public ThemeSettings(Color primary, Color secondary, Color background, Color text)
        {
            Id = Guid.NewGuid();
            PrimaryColor = primary;
            SecondaryColor = secondary;
            BackgroundColor = background;
            TextColor = text;
        }

        public Color PrimaryColor { get; private set; } = null!;
        public Color SecondaryColor { get; private set; } = null!;
        public Color BackgroundColor { get; private set; } = null!;
        public Color TextColor { get; private set; } = null!;



        public void UpdateColors(Color primary, Color secondary, Color background, Color text)
        {
            PrimaryColor = primary;
            SecondaryColor = secondary;
            BackgroundColor = background;
            TextColor = text;
        }
    }
}
