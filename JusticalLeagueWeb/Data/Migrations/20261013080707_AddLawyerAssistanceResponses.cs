using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JusticalLeagueWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLawyerAssistanceResponses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedAt",
                table: "AssistanceRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedLawyerUserId",
                table: "AssistanceRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeclinedByLawyerUserIds",
                table: "AssistanceRequests",
                type: "TEXT",
                maxLength: 4000,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedAt",
                table: "AssistanceRequests");

            migrationBuilder.DropColumn(
                name: "AssignedLawyerUserId",
                table: "AssistanceRequests");

            migrationBuilder.DropColumn(
                name: "DeclinedByLawyerUserIds",
                table: "AssistanceRequests");
        }
    }
}
