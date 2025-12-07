using KakuCms.Domain.Entities.Settings;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Persistence.Configurations.Settings
{
    public class ThemeSettingsConfiguration : IEntityTypeConfiguration<ThemeSettings>
    {
        public void Configure(EntityTypeBuilder<ThemeSettings> builder)
        {
            builder.ToTable("ThemeSettings");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();


            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.CreatedBy)
                .HasMaxLength(100);




            builder.OwnsOne(x => x.PrimaryColor, owned =>
            {
                owned.Property(c => c.Hex)
                    .HasColumnName("PrimaryColor")   
                    .HasMaxLength(9)                 
                    .IsRequired();
            });

            builder.OwnsOne(x => x.SecondaryColor, owned =>
            {
                owned.Property(c => c.Hex)
                    .HasColumnName("SecondaryColor")
                    .HasMaxLength(9)
                    .IsRequired();
            });

            builder.OwnsOne(x => x.BackgroundColor, owned =>
            {
                owned.Property(c => c.Hex)
                    .HasColumnName("BackgroundColor")
                    .HasMaxLength(9)
                    .IsRequired();
            });

            builder.OwnsOne(x => x.TextColor, owned =>
            {
                owned.Property(c => c.Hex)
                    .HasColumnName("TextColor")
                    .HasMaxLength(9)
                    .IsRequired();
            });


        }
    }
}
