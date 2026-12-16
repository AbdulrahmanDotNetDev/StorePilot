using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StorePilot.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveProductCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UQ_Products_Code",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Products",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Products_Code",
                table: "Products",
                column: "Code",
                unique: true);
        }
    }
}
