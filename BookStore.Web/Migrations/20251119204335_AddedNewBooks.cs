using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookStore.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddedNewBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "CategoryId", "Description", "Title", "YearPublished" },
                values: new object[,]
                {
                    { 23, "Anne Frank", 19, "The wartime diary of Anne Frank, offering a poignant glimpse into her life in hiding.", "The Diary of a Young Girl", 1947 },
                    { 24, "Bram Stoker", 23, "A gothic horror novel introducing Count Dracula and shaping vampire lore.", "Dracula", 1897 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24);
        }
    }
}
