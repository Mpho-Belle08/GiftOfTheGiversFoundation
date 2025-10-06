using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiftOfTheGiversFoundation.Migrations
{
    /// <inheritdoc />
    public partial class InitialSetupWithIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DisasterIncidents_ApplicationUser_ReportedByUserId",
                table: "DisasterIncidents");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceDonations_ApplicationUser_UserId",
                table: "ResourceDonations");

            migrationBuilder.AddForeignKey(
                name: "FK_DisasterIncidents_ApplicationUser_ReportedByUserId",
                table: "DisasterIncidents",
                column: "ReportedByUserId",
                principalTable: "ApplicationUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceDonations_ApplicationUser_UserId",
                table: "ResourceDonations",
                column: "UserId",
                principalTable: "ApplicationUser",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DisasterIncidents_ApplicationUser_ReportedByUserId",
                table: "DisasterIncidents");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceDonations_ApplicationUser_UserId",
                table: "ResourceDonations");

            migrationBuilder.AddForeignKey(
                name: "FK_DisasterIncidents_ApplicationUser_ReportedByUserId",
                table: "DisasterIncidents",
                column: "ReportedByUserId",
                principalTable: "ApplicationUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceDonations_ApplicationUser_UserId",
                table: "ResourceDonations",
                column: "UserId",
                principalTable: "ApplicationUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
