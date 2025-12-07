using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KakuCms.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "ThemeSettings",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "ThemeSettings",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "Tags",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Tags",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "Sliders",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Sliders",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "SliderItems",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "SliderItems",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "SiteSettings",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "SiteSettings",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "Posts",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Posts",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "Pages",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Pages",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "MenuItems",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "MenuItems",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "MediaFiles",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "MediaFiles",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "HomeSectionVisibilities",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "HomeSectionVisibilities",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "Categories",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Categories",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "AdsSettings",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "AdsSettings",
                newName: "LastModifiedAt");

            migrationBuilder.AddColumn<string>(
                name: "BackgroundColor_Value",
                table: "ThemeSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrimaryColor_Value",
                table: "ThemeSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SecondaryColor_Value",
                table: "ThemeSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TextColor_Value",
                table: "ThemeSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 12, 6, 1, 17, 52, 364, DateTimeKind.Utc).AddTicks(6758));

            migrationBuilder.UpdateData(
                table: "HomeSectionVisibilities",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 12, 6, 1, 17, 52, 364, DateTimeKind.Utc).AddTicks(6758));

            migrationBuilder.UpdateData(
                table: "Pages",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedAt", "PublishedAt" },
                values: new object[] { new DateTime(2025, 12, 6, 1, 17, 52, 364, DateTimeKind.Utc).AddTicks(6758), new DateTime(2025, 12, 6, 1, 17, 52, 364, DateTimeKind.Utc).AddTicks(6758) });

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 12, 6, 1, 17, 52, 364, DateTimeKind.Utc).AddTicks(6758));

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropColumn(
                name: "BackgroundColor_Value",
                table: "ThemeSettings");

            migrationBuilder.DropColumn(
                name: "PrimaryColor_Value",
                table: "ThemeSettings");

            migrationBuilder.DropColumn(
                name: "SecondaryColor_Value",
                table: "ThemeSettings");

            migrationBuilder.DropColumn(
                name: "TextColor_Value",
                table: "ThemeSettings");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "ThemeSettings",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "ThemeSettings",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "Tags",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "Tags",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "Sliders",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "Sliders",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "SliderItems",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "SliderItems",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "SiteSettings",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "SiteSettings",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "Posts",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "Posts",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "Pages",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "Pages",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "MenuItems",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "MenuItems",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "MediaFiles",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "MediaFiles",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "HomeSectionVisibilities",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "HomeSectionVisibilities",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "Categories",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "Categories",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "AdsSettings",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "AdsSettings",
                newName: "UpdatedAt");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 12, 4, 23, 10, 9, 709, DateTimeKind.Utc).AddTicks(5779));

            migrationBuilder.UpdateData(
                table: "HomeSectionVisibilities",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2025, 12, 4, 23, 10, 9, 709, DateTimeKind.Utc).AddTicks(5779));

            migrationBuilder.UpdateData(
                table: "Pages",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedAt", "PublishedAt" },
                values: new object[] { new DateTime(2025, 12, 4, 23, 10, 9, 709, DateTimeKind.Utc).AddTicks(5779), new DateTime(2025, 12, 4, 23, 10, 9, 709, DateTimeKind.Utc).AddTicks(5779) });

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2025, 12, 4, 23, 10, 9, 709, DateTimeKind.Utc).AddTicks(5779));
        }
    }
}
