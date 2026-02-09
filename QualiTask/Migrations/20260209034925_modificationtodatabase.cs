using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QualiTask.Migrations
{
    /// <inheritdoc />
    public partial class modificationtodatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EndedAt",
                table: "ProductPrices",
                newName: "UnactiveAt");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "ProductPrices",
                newName: "ActiveAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UnactiveAt",
                table: "ProductPrices",
                newName: "EndedAt");

            migrationBuilder.RenameColumn(
                name: "ActiveAt",
                table: "ProductPrices",
                newName: "CreatedAt");
        }
    }
}
