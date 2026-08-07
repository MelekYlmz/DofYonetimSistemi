using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DofYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddDofQualityApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DofQualityApprovals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DofRecordId = table.Column<int>(type: "int", nullable: false),
                    Decision = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    DecidedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DecidedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DofQualityApprovals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DofQualityApprovals_AspNetUsers_DecidedByUserId",
                        column: x => x.DecidedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DofQualityApprovals_DofRecords_DofRecordId",
                        column: x => x.DofRecordId,
                        principalTable: "DofRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DofQualityApprovals_DecidedByUserId",
                table: "DofQualityApprovals",
                column: "DecidedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DofQualityApprovals_DofRecordId",
                table: "DofQualityApprovals",
                column: "DofRecordId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DofQualityApprovals");
        }
    }
}
