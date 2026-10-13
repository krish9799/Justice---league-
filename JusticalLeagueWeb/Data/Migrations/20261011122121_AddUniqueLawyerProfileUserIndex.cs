using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JusticalLeagueWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueLawyerProfileUserIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_LawyerProfiles_UserId",
                table: "LawyerProfiles",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LawyerProfiles_UserId",
                table: "LawyerProfiles");
        }
    }
}
