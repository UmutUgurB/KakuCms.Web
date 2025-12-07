using KakuCms.Domain.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KakuCms.Persistence.Configurations.Settings
{
    public class ContactSettingsConfiguration : IEntityTypeConfiguration<ContactSettings>
    {
        public void Configure(EntityTypeBuilder<ContactSettings> builder)
        {
            builder.ToTable("ContactSettings");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Email).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Phone).HasMaxLength(50);
            builder.Property(x => x.Address).HasMaxLength(500);
            builder.Property(x => x.WorkingHours).HasMaxLength(200);
            builder.Property(x => x.GoogleMapsUrl).HasMaxLength(500);
            builder.Property(x => x.FacebookUrl).HasMaxLength(300);
            builder.Property(x => x.TwitterUrl).HasMaxLength(300);
            builder.Property(x => x.InstagramUrl).HasMaxLength(300);
            builder.Property(x => x.LinkedInUrl).HasMaxLength(300);
            builder.Property(x => x.YouTubeUrl).HasMaxLength(300);
        }
    }
}






