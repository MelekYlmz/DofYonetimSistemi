using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DofYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddSolutionTeamAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SolutionsTeams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DofRecordId = table.Column<int>(type: "int", nullable: false),
                    SolutionTeamManagerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SolutionTeamByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    AssignmentUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PlannedCompletionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolutionsTeams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SolutionsTeams_AspNetUsers_AssignmentUserId",
                        column: x => x.AssignmentUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SolutionsTeams_AspNetUsers_SolutionTeamByUserId",
                        column: x => x.SolutionTeamByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolutionsTeams_AspNetUsers_SolutionTeamManagerId",
                        column: x => x.SolutionTeamManagerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolutionsTeams_DofRecords_DofRecordId",
                        column: x => x.DofRecordId,
                        principalTable: "DofRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SolutionsTeams_AssignmentUserId",
                table: "SolutionsTeams",
                column: "AssignmentUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SolutionsTeams_DofRecordId",
                table: "SolutionsTeams",
                column: "DofRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_SolutionsTeams_SolutionTeamByUserId",
                table: "SolutionsTeams",
                column: "SolutionTeamByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SolutionsTeams_SolutionTeamManagerId",
                table: "SolutionsTeams",
                column: "SolutionTeamManagerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SolutionsTeams");
        }
    }
}
