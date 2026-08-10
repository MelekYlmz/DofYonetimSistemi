using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DofYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddTemporaryMeasureProcess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TemporaryMeasureDecisionByUserId",
                table: "DofRecords",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TemporaryMeasureDecisionDate",
                table: "DofRecords",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemporaryMeasureNotRequiredReason",
                table: "DofRecords",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TemporaryMeasureRequired",
                table: "DofRecords",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TemporaryMeasures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DofRecordId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ResponsibleUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PlannedCompletionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompletionDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ActualCompletionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemporaryMeasures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TemporaryMeasures_AspNetUsers_CompletedByUserId",
                        column: x => x.CompletedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TemporaryMeasures_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TemporaryMeasures_AspNetUsers_ResponsibleUserId",
                        column: x => x.ResponsibleUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TemporaryMeasures_DofRecords_DofRecordId",
                        column: x => x.DofRecordId,
                        principalTable: "DofRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DofRecords_TemporaryMeasureDecisionByUserId",
                table: "DofRecords",
                column: "TemporaryMeasureDecisionByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryMeasures_CompletedByUserId",
                table: "TemporaryMeasures",
                column: "CompletedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryMeasures_CreatedByUserId",
                table: "TemporaryMeasures",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryMeasures_DofRecordId",
                table: "TemporaryMeasures",
                column: "DofRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryMeasures_ResponsibleUserId",
                table: "TemporaryMeasures",
                column: "ResponsibleUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DofRecords_AspNetUsers_TemporaryMeasureDecisionByUserId",
                table: "DofRecords",
                column: "TemporaryMeasureDecisionByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DofRecords_AspNetUsers_TemporaryMeasureDecisionByUserId",
                table: "DofRecords");

            migrationBuilder.DropTable(
                name: "TemporaryMeasures");

            migrationBuilder.DropIndex(
                name: "IX_DofRecords_TemporaryMeasureDecisionByUserId",
                table: "DofRecords");

            migrationBuilder.DropColumn(
                name: "TemporaryMeasureDecisionByUserId",
                table: "DofRecords");

            migrationBuilder.DropColumn(
                name: "TemporaryMeasureDecisionDate",
                table: "DofRecords");

            migrationBuilder.DropColumn(
                name: "TemporaryMeasureNotRequiredReason",
                table: "DofRecords");

            migrationBuilder.DropColumn(
                name: "TemporaryMeasureRequired",
                table: "DofRecords");
        }
    }
}
