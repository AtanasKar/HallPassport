using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HallPassport.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddWeeklyClassCreatedByUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "HallWeeklyClasses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HallWeeklyClasses_CreatedByUserId",
                table: "HallWeeklyClasses",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_HallWeeklyClasses_AppUsers_CreatedByUserId",
                table: "HallWeeklyClasses",
                column: "CreatedByUserId",
                principalTable: "AppUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HallWeeklyClasses_AppUsers_CreatedByUserId",
                table: "HallWeeklyClasses");

            migrationBuilder.DropIndex(
                name: "IX_HallWeeklyClasses_CreatedByUserId",
                table: "HallWeeklyClasses");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "HallWeeklyClasses");
        }
    }
}
