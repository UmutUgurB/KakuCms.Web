using KakuCms.Domain.Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KakuCms.Persistence.Configurations.Content
{
    public class SliderConfiguration : IEntityTypeConfiguration<Slider>
    {
        public void Configure(EntityTypeBuilder<Slider> builder)
        {
            builder.ToTable("Sliders");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.IsActive)
                .IsRequired();


            builder.OwnsOne(x => x.Options, owned =>
            {
                owned.Property(o => o.AutoPlay)
                    .HasColumnName("AutoPlay")
                    .IsRequired();

                owned.Property(o => o.AutoPlayIntervalMs)
                    .HasColumnName("AutoPlayIntervalMs")
                    .IsRequired();

                owned.Property(o => o.ShowArrows)
                    .HasColumnName("ShowArrows")
                    .IsRequired();

                owned.Property(o => o.ShowIndicators)
                    .HasColumnName("ShowIndicators")
                    .IsRequired();
            });

        }
    }
}
