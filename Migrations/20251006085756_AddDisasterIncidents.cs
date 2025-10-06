using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiftOfTheGiversFoundation.Migrations
{
    /// <inheritdoc />
    public partial class AddDisasterIncidents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DisasterIncidents_ApplicationUser_ReportedByUserId",
                table: "DisasterIncidents");

            migrationBuilder.RenameColumn(
                name: "ReportedByUserId",
                table: "DisasterIncidents",
                newName: "ReportedByUserID");

            migrationBuilder.RenameIndex(
                name: "IX_DisasterIncidents_ReportedByUserId",
                table: "DisasterIncidents",
                newName: "IX_DisasterIncidents_ReportedByUserID");

            migrationBuilder.AlterColumn<int>(
                name: "ReportedByUserID",
                table: "DisasterIncidents",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "DisasterIncidents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_DisasterIncidents_Users_ReportedByUserID",
                table: "DisasterIncidents",
                column: "ReportedByUserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DisasterIncidents_Users_ReportedByUserID",
                table: "DisasterIncidents");

            migrationBuilder.RenameColumn(
                name: "ReportedByUserID",
                table: "DisasterIncidents",
                newName: "ReportedByUserId");

            migrationBuilder.RenameIndex(
                name: "IX_DisasterIncidents_ReportedByUserID",
                table: "DisasterIncidents",
                newName: "IX_DisasterIncidents_ReportedByUserId");

            migrationBuilder.AlterColumn<string>(
                name: "ReportedByUserId",
                table: "DisasterIncidents",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "DisasterIncidents",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddForeignKey(
                name: "FK_DisasterIncidents_ApplicationUser_ReportedByUserId",
                table: "DisasterIncidents",
                column: "ReportedByUserId",
                principalTable: "ApplicationUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
