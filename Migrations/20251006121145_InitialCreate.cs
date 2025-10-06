using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiftOfTheGiversFoundation.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResourceDonations_DisasterIncidents_DisasterIncidentID",
                table: "ResourceDonations");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceDonations_Users_UserID",
                table: "ResourceDonations");

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceDonations_DisasterIncidents_DisasterIncidentID",
                table: "ResourceDonations",
                column: "DisasterIncidentID",
                principalTable: "DisasterIncidents",
                principalColumn: "IncidentID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceDonations_Users_UserID",
                table: "ResourceDonations",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.SetNull);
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
    }
}
