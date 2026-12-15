using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlincaSoftApi.Migrations
{
    /// <inheritdoc />
    public partial class AddSeo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MetaDescription_Az",
                table: "Services",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaDescription_En",
                table: "Services",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaDescription_Ru",
                table: "Services",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle_Az",
                table: "Services",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle_En",
                table: "Services",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle_Ru",
                table: "Services",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_Az",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_En",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_Ru",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaDescription_Az",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaDescription_En",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaDescription_Ru",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle_Az",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle_En",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle_Ru",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Projects",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_Az",
                table: "ProjectImages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_En",
                table: "ProjectImages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_Ru",
                table: "ProjectImages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaDescription_Az",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaDescription_En",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaDescription_Ru",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle_Az",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle_En",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle_Ru",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LogoAlt_Az",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LogoAlt_En",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LogoAlt_Ru",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_Az",
                table: "Blogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_En",
                table: "Blogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_Ru",
                table: "Blogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_Az",
                table: "Abouts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_En",
                table: "Abouts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageAlt_Ru",
                table: "Abouts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "PageSeos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Page = table.Column<int>(type: "int", nullable: false),
                    MetaTitle_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetaTitle_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetaTitle_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetaDescription_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetaDescription_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetaDescription_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PageSeos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SeoSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SiteName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SiteUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OgImageUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FaviconUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DefaultTitle_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DefaultTitle_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DefaultTitle_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DefaultDescription_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DefaultDescription_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DefaultDescription_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OgImageAlt_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OgImageAlt_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OgImageAlt_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeoSettings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Slug",
                table: "Projects",
                column: "Slug",
                unique: true,
                filter: "[IsDeleted] = 0 AND [Slug] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_PageSeos_Page",
                table: "PageSeos",
                column: "Page",
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PageSeos");

            migrationBuilder.DropTable(
                name: "SeoSettings");

            migrationBuilder.DropIndex(
                name: "IX_Projects_Slug",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "MetaDescription_Az",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "MetaDescription_En",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "MetaDescription_Ru",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "MetaTitle_Az",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "MetaTitle_En",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "MetaTitle_Ru",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ImageAlt_Az",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ImageAlt_En",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ImageAlt_Ru",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "MetaDescription_Az",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "MetaDescription_En",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "MetaDescription_Ru",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "MetaTitle_Az",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "MetaTitle_En",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "MetaTitle_Ru",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ImageAlt_Az",
                table: "ProjectImages");

            migrationBuilder.DropColumn(
                name: "ImageAlt_En",
                table: "ProjectImages");

            migrationBuilder.DropColumn(
                name: "ImageAlt_Ru",
                table: "ProjectImages");

            migrationBuilder.DropColumn(
                name: "MetaDescription_Az",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MetaDescription_En",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MetaDescription_Ru",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MetaTitle_Az",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MetaTitle_En",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MetaTitle_Ru",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "LogoAlt_Az",
                table: "Partners");

            migrationBuilder.DropColumn(
                name: "LogoAlt_En",
                table: "Partners");

            migrationBuilder.DropColumn(
                name: "LogoAlt_Ru",
                table: "Partners");

            migrationBuilder.DropColumn(
                name: "ImageAlt_Az",
                table: "Blogs");

            migrationBuilder.DropColumn(
                name: "ImageAlt_En",
                table: "Blogs");

            migrationBuilder.DropColumn(
                name: "ImageAlt_Ru",
                table: "Blogs");

            migrationBuilder.DropColumn(
                name: "ImageAlt_Az",
                table: "Abouts");

            migrationBuilder.DropColumn(
                name: "ImageAlt_En",
                table: "Abouts");

            migrationBuilder.DropColumn(
                name: "ImageAlt_Ru",
                table: "Abouts");
        }
    }
}
