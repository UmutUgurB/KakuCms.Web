using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KakuCms.Persistence.Migrations
{
    public partial class AddMenuItemsAndPageShowInMenuAndSettings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ShowInMenu",
                table: "Pages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "CommentSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    RequiresApproval = table.Column<bool>(type: "bit", nullable: false),
                    AllowAnonymousComments = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommentSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecipientEmail = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    EnableCaptcha = table.Column<bool>(type: "bit", nullable: false),
                    SuccessMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Pages",
                columns: new[] { "Id", "Title", "Slug", "Content", "PageType", "Status", "PublishedAt", "SeoTitle", "SeoDescription", "HeroTitle", "HeroSubtitle", "ShowInMenu", "IsDeleted", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("33333333-3333-3333-3333-333333333333"), "Hakkımızda", "hakkimizda", "<p>Bu site KakuCMS ile yönetilmektedir.</p>", 1, 2, DateTime.UtcNow, "Hakkımızda", "Şirketimiz hakkında bilgiler", "Biz Kimiz?", "Hikayemiz ve vizyonumuz", true, false, DateTime.UtcNow, "system" });

            migrationBuilder.InsertData(
                table: "CommentSettings",
                columns: new[] { "Id", "IsEnabled", "RequiresApproval", "AllowAnonymousComments", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("77777777-7777-7777-7777-777777777777"), true, true, false, DateTime.UtcNow, "system" });

            migrationBuilder.InsertData(
                table: "ContactSettings",
                columns: new[] { "Id", "RecipientEmail", "EnableCaptcha", "SuccessMessage", "ErrorMessage", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("88888888-8888-8888-8888-888888888888"), "info@kakucms.com", true, "Mesajınız başarıyla gönderildi. En kısa sürede size dönüş yapacağız.", "Mesaj gönderilirken bir hata oluştu. Lütfen daha sonra tekrar deneyiniz.", DateTime.UtcNow, "system" });

            migrationBuilder.InsertData(
                table: "ThemeSettings",
                columns: new[] { "Id", "SiteName", "SiteDescription", "SiteLogo", "PrimaryColor", "SecondaryColor", "AccentColor", "FontFamily", "HeaderScripts", "FooterScripts", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), "KakuCMS", "Modern ve Esnek CMS", "/images/logo.png", "#007bff", "#6c757d", "#28a745", "Roboto, sans-serif", null, null, DateTime.UtcNow, "system" });

            migrationBuilder.InsertData(
                table: "AdsSettings",
                columns: new[] { "Id", "HeaderAd", "SidebarAd", "FooterAd", "InContentAd", "PopupAd", "EnableAds", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), null, null, null, null, null, true, DateTime.UtcNow, "system" });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "Title", "Url", "Order", "IsActive", "ParentId", "IsDeleted", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("99999999-9999-9999-9999-999999999999"), "Ana Sayfa", "/", 1, true, null, false, DateTime.UtcNow, "system" });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "Title", "Url", "Order", "IsActive", "ParentId", "IsDeleted", "CreatedAt", "CreatedBy" },
                values: new object[] { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Hakkımızda", "/hakkimizda", 2, true, null, false, DateTime.UtcNow, "system" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CommentSettings");

            migrationBuilder.DropTable(
                name: "ContactSettings");

            migrationBuilder.DropColumn(
                name: "ShowInMenu",
                table: "Pages");

            migrationBuilder.DeleteData(
                table: "Pages",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "ThemeSettings",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.DeleteData(
                table: "AdsSettings",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"));

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999999"));

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));
        }
    }
}






