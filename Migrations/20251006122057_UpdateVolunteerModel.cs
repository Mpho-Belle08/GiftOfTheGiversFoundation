using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiftOfTheGiversFoundation.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVolunteerModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Volunteers_Users_UserID1",
                table: "Volunteers");

            migrationBuilder.DropIndex(
                name: "IX_Volunteers_UserID1",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "UserID1",
                table: "Volunteers");

            migrationBuilder.AlterColumn<int>(
                name: "UserID",
                table: "Volunteers",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "AdditionalNotes",
                table: "Volunteers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationDate",
                table: "Volunteers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Volunteers_UserID",
                table: "Volunteers",
                column: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_Volunteers_Users_UserID",
                table: "Volunteers",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Volunteers_Users_UserID",
                table: "Volunteers");

            migrationBuilder.DropIndex(
                name: "IX_Volunteers_UserID",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "AdditionalNotes",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "RegistrationDate",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Volunteers");

            migrationBuilder.AlterColumn<string>(
                name: "UserID",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "UserID1",
                table: "Volunteers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Volunteers_UserID1",
                table: "Volunteers",
                column: "UserID1");

            migrationBuilder.AddForeignKey(
                name: "FK_Volunteers_Users_UserID1",
                table: "Volunteers",
                column: "UserID1",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
