using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JusticalLeagueWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLawyerVerificationDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VerificationDocumentFileName",
                table: "LawyerProfiles",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerificationDocumentPath",
                table: "LawyerProfiles",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VerificationDocumentFileName",
                table: "LawyerProfiles");

            migrationBuilder.DropColumn(
                name: "VerificationDocumentPath",
                table: "LawyerProfiles");
        }
    }
}
