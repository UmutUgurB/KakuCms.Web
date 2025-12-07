using KakuCms.Domain.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KakuCms.Persistence.Configurations.Settings
{
    public class AdsSettingsConfiguration : IEntityTypeConfiguration<AdsSettings>
    {
        public void Configure(EntityTypeBuilder<AdsSettings> builder)
        {
            builder.ToTable("AdsSettings");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.IsGoogleAdsEnabled).IsRequired();

            builder.Property(x => x.GoogleAdsClientId)
                .HasMaxLength(200);

            builder.Property(x => x.CreatedAt).IsRequired();

            builder.OwnsMany(x => x.Scripts, owned =>
            {
                owned.ToTable("AdScriptSnippets");

                owned.WithOwner().HasForeignKey("AdsSettingsId");


                owned.Property<int>("Id");
                owned.HasKey("Id");

                owned.Property(s => s.Key)
                    .HasColumnName("Key")
                    .HasMaxLength(100)
                    .IsRequired();

                owned.Property(s => s.Content)
                    .HasColumnName("Content")
                    .HasMaxLength(2000)
                    .IsRequired();


                owned.Property(s => s.IsEnabled)
                    .HasColumnName("IsEnabled")
                    .IsRequired();
            });
        }
    }
}
