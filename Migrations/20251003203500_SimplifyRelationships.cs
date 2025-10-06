using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiftOfTheGiversFoundation.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Volunteers_ApplicationUser_UserID",
                table: "Volunteers");

            migrationBuilder.DropIndex(
                name: "IX_Volunteers_UserID",
                table: "Volunteers");

            migrationBuilder.AlterColumn<string>(
                name: "UserID",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "UserID1",
                table: "Volunteers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserID1",
                table: "Donations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VolunteerProfileVolunteerID",
                table: "ApplicationUser",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Volunteers_UserID1",
                table: "Volunteers",
                column: "UserID1");

            migrationBuilder.CreateIndex(
                name: "IX_Donations_UserID1",
                table: "Donations",
                column: "UserID1");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationUser_VolunteerProfileVolunteerID",
                table: "ApplicationUser",
                column: "VolunteerProfileVolunteerID");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationUser_Volunteers_VolunteerProfileVolunteerID",
                table: "ApplicationUser",
                column: "VolunteerProfileVolunteerID",
                principalTable: "Volunteers",
                principalColumn: "VolunteerID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Donations_Users_UserID1",
                table: "Donations",
                column: "UserID1",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_Volunteers_Users_UserID1",
                table: "Volunteers",
                column: "UserID1",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationUser_Volunteers_VolunteerProfileVolunteerID",
                table: "ApplicationUser");

            migrationBuilder.DropForeignKey(
                name: "FK_Donations_Users_UserID1",
                table: "Donations");

            migrationBuilder.DropForeignKey(
                name: "FK_Volunteers_Users_UserID1",
                table: "Volunteers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Volunteers_UserID1",
                table: "Volunteers");

            migrationBuilder.DropIndex(
                name: "IX_Donations_UserID1",
                table: "Donations");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationUser_VolunteerProfileVolunteerID",
                table: "ApplicationUser");

            migrationBuilder.DropColumn(
                name: "UserID1",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "UserID1",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "VolunteerProfileVolunteerID",
                table: "ApplicationUser");

            migrationBuilder.AlterColumn<string>(
                name: "UserID",
                table: "Volunteers",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Volunteers_UserID",
                table: "Volunteers",
                column: "UserID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Volunteers_ApplicationUser_UserID",
                table: "Volunteers",
                column: "UserID",
                principalTable: "ApplicationUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
