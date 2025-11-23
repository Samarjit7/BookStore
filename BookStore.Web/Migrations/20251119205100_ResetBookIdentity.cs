using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore.Web.Migrations
{
    /// <inheritdoc />
    public partial class ResetBookIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE sqlite_sequence SET seq = 100 WHERE name = 'Books';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE sqlite_sequence SET seq = 24 WHERE name = 'Books';");
        }
    }
}
