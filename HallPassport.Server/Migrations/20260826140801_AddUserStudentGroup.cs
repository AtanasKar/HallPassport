using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HallPassport.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddUserStudentGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StudentGroup",
                table: "AppUsers",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentGroup",
                table: "AppUsers");
        }
    }
}
