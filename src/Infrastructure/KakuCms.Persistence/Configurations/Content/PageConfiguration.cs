using KakuCms.Domain.Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KakuCms.Persistence.Configurations.Content
{
    public class PageConfiguration : IEntityTypeConfiguration<Page>
    {
        public void Configure(EntityTypeBuilder<Page> builder)
        {
            builder.ToTable("Pages");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Slug)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(x => x.Slug)
                .IsUnique();

            builder.Property(x => x.Content)
                .IsRequired();

            builder.Property(x => x.SeoTitle)
                .HasMaxLength(200);

            builder.Property(x => x.SeoDescription)
                .HasMaxLength(300);

            builder.Property(x => x.HeroTitle)
                .HasMaxLength(200);

            builder.Property(x => x.HeroSubtitle)
                .HasMaxLength(300);

            builder.Property(x => x.ShowInMenu)
                .IsRequired()
                .HasDefaultValue(false);
        }
    }
}
