using KakuCms.Domain.Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KakuCms.Persistence.Configurations.Content
{
    public class SliderItemConfiguration : IEntityTypeConfiguration<SliderItem>
    {
        public void Configure(EntityTypeBuilder<SliderItem> builder)
        {
            builder.ToTable("SliderItems");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.SubTitle)
                .HasMaxLength(300);

            builder.Property(x => x.ButtonText)
                .HasMaxLength(100);

            builder.Property(x => x.ButtonUrl)
                .HasMaxLength(300);

            builder.Property(x => x.Order)
                .IsRequired();

            builder.Property(x => x.IsVisible)
                .IsRequired();

            builder.HasOne(x => x.Slider)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.SliderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
