using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DofYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddDofRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DofRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DofNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    ProcessSource = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DofType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NotificationMethod = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DetectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    FactoryId = table.Column<int>(type: "int", nullable: false),
                    ProductionSiteId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DofRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DofRecords_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DofRecords_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DofRecords_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DofRecords_Factories_FactoryId",
                        column: x => x.FactoryId,
                        principalTable: "Factories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DofRecords_ProductionSites_ProductionSiteId",
                        column: x => x.ProductionSiteId,
                        principalTable: "ProductionSites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DofRecords_CompanyId",
                table: "DofRecords",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_DofRecords_CreatedByUserId",
                table: "DofRecords",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DofRecords_DepartmentId",
                table: "DofRecords",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_DofRecords_DofNumber",
                table: "DofRecords",
                column: "DofNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DofRecords_FactoryId",
                table: "DofRecords",
                column: "FactoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DofRecords_ProductionSiteId",
                table: "DofRecords",
                column: "ProductionSiteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DofRecords");
        }
    }
}
