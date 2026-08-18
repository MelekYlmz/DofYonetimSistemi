using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DofYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class CleanUpSolutionTeamAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SolutionsTeams_AspNetUsers_AssignmentUserId",
                table: "SolutionsTeams");

            migrationBuilder.DropIndex(
                name: "IX_SolutionsTeams_AssignmentUserId",
                table: "SolutionsTeams");

            migrationBuilder.DropColumn(
                name: "AssignmentUserId",
                table: "SolutionsTeams");

            migrationBuilder.DropColumn(
                name: "PlannedCompletionDate",
                table: "SolutionsTeams");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignmentUserId",
                table: "SolutionsTeams",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedCompletionDate",
                table: "SolutionsTeams",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_SolutionsTeams_AssignmentUserId",
                table: "SolutionsTeams",
                column: "AssignmentUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_SolutionsTeams_AspNetUsers_AssignmentUserId",
                table: "SolutionsTeams",
                column: "AssignmentUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
