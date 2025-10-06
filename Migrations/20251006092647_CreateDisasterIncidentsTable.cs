using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiftOfTheGiversFoundation.Migrations
{
    /// <inheritdoc />
    public partial class CreateDisasterIncidentsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DisasterIncidents_Users_ReportedByUserID",
                table: "DisasterIncidents");

            migrationBuilder.AddForeignKey(
                name: "FK_DisasterIncidents_Users_ReportedByUserID",
                table: "DisasterIncidents",
                column: "ReportedByUserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DisasterIncidents_Users_ReportedByUserID",
                table: "DisasterIncidents");

            migrationBuilder.AddForeignKey(
                name: "FK_DisasterIncidents_Users_ReportedByUserID",
                table: "DisasterIncidents",
                column: "ReportedByUserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
