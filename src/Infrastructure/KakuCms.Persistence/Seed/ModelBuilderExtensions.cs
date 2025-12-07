using KakuCms.Domain.Entities.Content;
using KakuCms.Domain.Entities.Settings;
using KakuCms.Domain.Enums;
using KakuCms.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace KakuCms.Persistence.Seed
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var now = DateTime.UtcNow;


            var catGeneralId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var tagGeneralId = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var aboutPageId = Guid.Parse("33333333-3333-3333-3333-333333333333");
            var homeSectionAboutId = Guid.Parse("44444444-4444-4444-4444-444444444444");
            var themeSettingsId = Guid.Parse("55555555-5555-5555-5555-555555555555");
            var adsSettingsId = Guid.Parse("66666666-6666-6666-6666-666666666666");
            var commentSettingsId = Guid.Parse("77777777-7777-7777-7777-777777777777");
            var contactSettingsId = Guid.Parse("88888888-8888-8888-8888-888888888888");
            var homeMenuId = Guid.Parse("99999999-9999-9999-9999-999999999999");
            var aboutMenuId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");


            modelBuilder.Entity<Category>().HasData(new
            {
                Id = catGeneralId,
                Name = "Genel",
                Slug = "genel",
                Description = "Genel içerikler",
                ParentId = (Guid?)null,
                IsDeleted = false,
                CreatedAt = now,
                CreatedBy = "system"
            });


            modelBuilder.Entity<Tag>().HasData(new
            {
                Id = tagGeneralId,
                Name = "Genel",
                Slug = "genel",
                IsDeleted = false,
                CreatedAt = now,
                CreatedBy = "system"
            });


            modelBuilder.Entity<Page>().HasData(new
            {
                Id = aboutPageId,
                Title = "Hakkımızda",
                Slug = "hakkimizda",
                Content = "<p>Bu site KakuCMS ile yönetilmektedir.</p>",
                PageType = PageType.About,
                Status = PostStatus.Published,
                PublishedAt = now,
                SeoTitle = "Hakkımızda",
                SeoDescription = "Şirketimiz hakkında bilgiler",
                HeroTitle = "Biz Kimiz?",
                HeroSubtitle = "Hikayemiz ve vizyonumuz",
                ShowInMenu = true,
                IsDeleted = false,
                CreatedAt = now,
                CreatedBy = "system"
            });


            modelBuilder.Entity<HomeSectionVisibility>().HasData(new
            {
                Id = homeSectionAboutId,
                Key = "about_section",
                IsVisible = true,
                Order = 1,
                CreatedAt = now,
                CreatedBy = "system",
                IsDeleted = false
            });


            modelBuilder.Entity<ThemeSettings>().HasData(new
            {
                Id = themeSettingsId,
                SiteName = "KakuCMS",
                SiteDescription = "Modern ve Esnek CMS",
                SiteLogo = "/images/logo.png",
                PrimaryColor = "#007bff",
                SecondaryColor = "#6c757d",
                AccentColor = "#28a745",
                FontFamily = "Roboto, sans-serif",
                HeaderScripts = (string?)null,
                FooterScripts = (string?)null,
                CreatedAt = now,
                CreatedBy = "system"
            });


            modelBuilder.Entity<AdsSettings>().HasData(new
            {
                Id = adsSettingsId,
                HeaderAd = (string?)null,
                SidebarAd = (string?)null,
                FooterAd = (string?)null,
                InContentAd = (string?)null,
                PopupAd = (string?)null,
                EnableAds = true,
                CreatedAt = now,
                CreatedBy = "system"
            });


            modelBuilder.Entity<CommentSettings>().HasData(new
            {
                Id = commentSettingsId,
                IsEnabled = true,
                RequiresApproval = true,
                AllowAnonymousComments = false,
                CreatedAt = now,
                CreatedBy = "system"
            });


            modelBuilder.Entity<ContactSettings>().HasData(new
            {
                Id = contactSettingsId,
                RecipientEmail = "info@kakucms.com",
                EnableCaptcha = true,
                SuccessMessage = "Mesajınız başarıyla gönderildi. En kısa sürede size dönüş yapacağız.",
                ErrorMessage = "Mesaj gönderilirken bir hata oluştu. Lütfen daha sonra tekrar deneyiniz.",
                CreatedAt = now,
                CreatedBy = "system"
            });


            modelBuilder.Entity<MenuItem>().HasData(
                new
                {
                    Id = homeMenuId,
                    Title = "Ana Sayfa",
                    Url = "/",
                    Order = 1,
                    IsActive = true,
                    ParentId = (Guid?)null,
                    IsDeleted = false,
                    CreatedAt = now,
                    CreatedBy = "system"
                },
                new
                {
                    Id = aboutMenuId,
                    Title = "Hakkımızda",
                    Url = "/hakkimizda",
                    Order = 2,
                    IsActive = true,
                    ParentId = (Guid?)null,
                    IsDeleted = false,
                    CreatedAt = now,
                    CreatedBy = "system"
                }
            );
        }
    }
}
