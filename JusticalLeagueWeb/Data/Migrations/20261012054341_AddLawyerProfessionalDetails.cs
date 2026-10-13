using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JusticalLeagueWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLawyerProfessionalDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdditionalLegalQualifications",
                table: "LawyerProfiles",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PracticeAreas",
                table: "LawyerProfiles",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProfessionalBiography",
                table: "LawyerProfiles",
                type: "TEXT",
                maxLength: 3000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProfessionalMemberships",
                table: "LawyerProfiles",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UniversityOrInstitution",
                table: "LawyerProfiles",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdditionalLegalQualifications",
                table: "LawyerProfiles");

            migrationBuilder.DropColumn(
                name: "PracticeAreas",
                table: "LawyerProfiles");

            migrationBuilder.DropColumn(
                name: "ProfessionalBiography",
                table: "LawyerProfiles");

            migrationBuilder.DropColumn(
                name: "ProfessionalMemberships",
                table: "LawyerProfiles");

            migrationBuilder.DropColumn(
                name: "UniversityOrInstitution",
                table: "LawyerProfiles");
        }
    }
}
