using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DasherAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddLikesDislikesSoldToProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Dislikes",
                table: "Products",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Likes",
                table: "Products",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Sold",
                table: "Products",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id_Product",
                keyValue: 1,
                columns: new[] { "Dislikes", "Likes", "Sold" },
                values: new object[] { 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id_Product",
                keyValue: 2,
                columns: new[] { "Dislikes", "Likes", "Sold" },
                values: new object[] { 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id_Product",
                keyValue: 3,
                columns: new[] { "Dislikes", "Likes", "Sold" },
                values: new object[] { 0, 0, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Dislikes",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Likes",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Sold",
                table: "Products");
        }
    }
}
