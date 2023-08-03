using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddEMSTransferProcessReqeustsDashboard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMSTransferProcesRequestsDashboards",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    StatusId = table.Column<int>(nullable: false),
                    GradeEn = table.Column<string>(nullable: true),
                    GradeAr = table.Column<string>(nullable: true),
                    SectorId = table.Column<string>(nullable: true),
                    SectorEn = table.Column<string>(nullable: true),
                    SectorAr = table.Column<string>(nullable: true),
                    SourcePortId = table.Column<string>(nullable: true),
                    SourcePortEn = table.Column<string>(nullable: true),
                    SourcePortAr = table.Column<string>(nullable: true),
                    DestinsionPortId = table.Column<string>(nullable: true),
                    DestinsionPortEn = table.Column<string>(nullable: true),
                    DestinsionPortAr = table.Column<string>(nullable: true),
                    FinanicalImpact = table.Column<bool>(nullable: true),
                    JobTitle = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    RequestId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSTransferProcesRequestsDashboards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSTransferProcesRequestsDashboards_RequestStatuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "RequestStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "EMSGeneralConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("795753f0-7909-452b-af93-9be9e411c308"),
                columns: new[] { "MaxPercentagePerDept", "MinGrade" },
                values: new object[] { 15, 3 });

            migrationBuilder.CreateIndex(
                name: "IX_EMSTransferProcesRequestsDashboards_StatusId",
                table: "EMSTransferProcesRequestsDashboards",
                column: "StatusId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.UpdateData(
                table: "EMSGeneralConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("795753f0-7909-452b-af93-9be9e411c308"),
                columns: new[] { "MaxPercentagePerDept", "MinGrade" },
                values: new object[] { 3, 15 });
        }
    }
}
