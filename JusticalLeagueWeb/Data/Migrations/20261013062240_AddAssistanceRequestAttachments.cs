using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JusticalLeagueWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAssistanceRequestAttachments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssistanceRequestAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AssistanceRequestId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    FileName = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    ContentType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ProtectedContents = table.Column<byte[]>(type: "BLOB", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssistanceRequestAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssistanceRequestAttachments_AssistanceRequests_AssistanceRequestId",
                        column: x => x.AssistanceRequestId,
                        principalTable: "AssistanceRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestAttachments_AssistanceRequestId",
                table: "AssistanceRequestAttachments",
                column: "AssistanceRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestAttachments_UserId_AssistanceRequestId",
                table: "AssistanceRequestAttachments",
                columns: new[] { "UserId", "AssistanceRequestId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssistanceRequestAttachments");
        }
    }
}
