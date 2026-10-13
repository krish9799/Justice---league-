using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JusticalLeagueWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddVictimProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VictimProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    PreferredLanguage = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    State = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    District = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    AssistanceFor = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PreferredLawyerLanguage = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    NeedsFreeLegalAid = table.Column<bool>(type: "INTEGER", nullable: false),
                    AssistancePreferences = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VictimProfiles", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VictimProfiles");
        }
    }
}
