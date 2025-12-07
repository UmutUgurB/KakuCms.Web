using KakuCms.Domain.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KakuCms.Persistence.Configurations.Settings
{
    public class CommentSettingsConfiguration : IEntityTypeConfiguration<CommentSettings>
    {
        public void Configure(EntityTypeBuilder<CommentSettings> builder)
        {
            builder.ToTable("CommentSettings");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.IsEnabled).IsRequired();
            builder.Property(x => x.RequireApproval).IsRequired();
            builder.Property(x => x.AllowAnonymous).IsRequired();
            builder.Property(x => x.RequireEmail).IsRequired();
            builder.Property(x => x.AllowReplies).IsRequired();
            builder.Property(x => x.MaxDepth).IsRequired();

            builder.Property(x => x.RecaptchaSiteKey).HasMaxLength(100);
            builder.Property(x => x.RecaptchaSecretKey).HasMaxLength(100);
        }
    }
}






