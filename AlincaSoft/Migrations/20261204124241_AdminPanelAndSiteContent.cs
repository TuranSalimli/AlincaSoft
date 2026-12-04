using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlincaSoftApi.Migrations
{
    /// <inheritdoc />
    public partial class AdminPanelAndSiteContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "ContactUss",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Budget",
                table: "ContactUss",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Company",
                table: "ContactUss",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Services",
                table: "ContactUss",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ContactUss",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "ContactUss",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "GitHub",
                table: "ContactInfos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ContentBlocks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Section = table.Column<int>(type: "int", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Title_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subtitle_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subtitle_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subtitle_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentBlocks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Accent = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Tag_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tag_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tag_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Features_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Features_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Features_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Tag_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tag_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tag_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Points_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Points_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Points_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Stats",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Label_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Label_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Label_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TechGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Label_Az = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Label_En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Label_Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Items = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechGroups", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContactUss_Status_CreatedAt",
                table: "ContactUss",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ContentBlocks_Section",
                table: "ContentBlocks",
                column: "Section");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Slug",
                table: "Products",
                column: "Slug",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Services_Slug",
                table: "Services",
                column: "Slug",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_TechGroups_Slug",
                table: "TechGroups",
                column: "Slug",
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContentBlocks");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Stats");

            migrationBuilder.DropTable(
                name: "TechGroups");

            migrationBuilder.DropIndex(
                name: "IX_ContactUss_Status_CreatedAt",
                table: "ContactUss");

            migrationBuilder.DropColumn(
                name: "Budget",
                table: "ContactUss");

            migrationBuilder.DropColumn(
                name: "Company",
                table: "ContactUss");

            migrationBuilder.DropColumn(
                name: "Services",
                table: "ContactUss");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ContactUss");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "ContactUss");

            migrationBuilder.DropColumn(
                name: "GitHub",
                table: "ContactInfos");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "ContactUss",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
