using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlincaSoftApi.Migrations
{
    /// <inheritdoc />
    public partial class RestoreCategoriesInUse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Earlier versions allowed deleting a category that still had projects. With soft-delete
            // query filters those projects would disappear from every list, so restore such categories.
            migrationBuilder.Sql(
                """
                UPDATE c SET c.IsDeleted = 0
                FROM Categories AS c
                WHERE c.IsDeleted = 1
                  AND EXISTS (SELECT 1 FROM Projects AS p WHERE p.CategoryId = c.Id AND p.IsDeleted = 0);
                """);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
