using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiftOfTheGiversFoundation.Migrations
{
    /// <inheritdoc />
    public partial class AddResourceDonations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResourceDonations_ApplicationUser_UserId",
                table: "ResourceDonations");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "ResourceDonations",
                newName: "UserID");

            migrationBuilder.RenameIndex(
                name: "IX_ResourceDonations_UserId",
                table: "ResourceDonations",
                newName: "IX_ResourceDonations_UserID");

            migrationBuilder.AlterColumn<int>(
                name: "UserID",
                table: "ResourceDonations",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DonorName",
                table: "ResourceDonations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "DisasterIncidentID",
                table: "ResourceDonations",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "DisasterIncidents",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "DisasterIncidents",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "DisasterIncidents",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.CreateIndex(
                name: "IX_ResourceDonations_DisasterIncidentID",
                table: "ResourceDonations",
                column: "DisasterIncidentID");

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceDonations_DisasterIncidents_DisasterIncidentID",
                table: "ResourceDonations",
                column: "DisasterIncidentID",
                principalTable: "DisasterIncidents",
                principalColumn: "IncidentID");

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceDonations_Users_UserID",
                table: "ResourceDonations",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResourceDonations_DisasterIncidents_DisasterIncidentID",
                table: "ResourceDonations");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceDonations_Users_UserID",
                table: "ResourceDonations");

            migrationBuilder.DropIndex(
                name: "IX_ResourceDonations_DisasterIncidentID",
                table: "ResourceDonations");

            migrationBuilder.DropColumn(
                name: "DisasterIncidentID",
                table: "ResourceDonations");

            migrationBuilder.RenameColumn(
                name: "UserID",
                table: "ResourceDonations",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ResourceDonations_UserID",
                table: "ResourceDonations",
                newName: "IX_ResourceDonations_UserId");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "ResourceDonations",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DonorName",
                table: "ResourceDonations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "DisasterIncidents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "DisasterIncidents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "DisasterIncidents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceDonations_ApplicationUser_UserId",
                table: "ResourceDonations",
                column: "UserId",
                principalTable: "ApplicationUser",
                principalColumn: "Id");
        }
    }
}
