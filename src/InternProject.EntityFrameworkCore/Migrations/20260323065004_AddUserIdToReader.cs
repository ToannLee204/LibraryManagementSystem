using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternProject.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToReader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "Readers",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Readers");
        }
    }
}
