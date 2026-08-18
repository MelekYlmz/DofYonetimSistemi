using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DofYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddRootCauseAnalysis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RootCauseAnalyses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DofRecordId = table.Column<int>(type: "int", nullable: false),
                    RootCause = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RootCauseAnalyses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RootCauseAnalyses_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RootCauseAnalyses_DofRecords_DofRecordId",
                        column: x => x.DofRecordId,
                        principalTable: "DofRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RootCauseAnalyses_CreatedByUserId",
                table: "RootCauseAnalyses",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RootCauseAnalyses_DofRecordId",
                table: "RootCauseAnalyses",
                column: "DofRecordId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RootCauseAnalyses");
        }
    }
}
