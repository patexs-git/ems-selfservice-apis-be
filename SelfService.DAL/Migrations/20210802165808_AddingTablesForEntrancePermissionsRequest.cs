using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddingTablesForEntrancePermissionsRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EntrancePermissionsRequestStatus",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameEn = table.Column<string>(nullable: true),
                    NameAr = table.Column<string>(nullable: true),
                    StatusCode = table.Column<string>(nullable: true),
                    StatusColor = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrancePermissionsRequestStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EntrancePermissionsRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    RequestOrder = table.Column<string>(nullable: true),
                    VisitorName = table.Column<string>(nullable: true),
                    NationalIdIqamaId = table.Column<string>(nullable: true),
                    MobileNumber = table.Column<string>(nullable: true),
                    CompanyName = table.Column<string>(nullable: true),
                    VisitReason = table.Column<string>(nullable: true),
                    VisitTime = table.Column<DateTime>(nullable: false),
                    Department = table.Column<string>(nullable: true),
                    EmployeeName = table.Column<string>(nullable: true),
                    BuildingNumber = table.Column<string>(nullable: true),
                    FloorNumber = table.Column<string>(nullable: true),
                    VisDateTimeFrom = table.Column<DateTime>(nullable: false),
                    VisitDateTimeTo = table.Column<DateTime>(nullable: false),
                    StatusId = table.Column<int>(nullable: true),
                    CardNumber = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrancePermissionsRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntrancePermissionsRequests_EntrancePermissionsRequestStatus_StatusId",
                        column: x => x.StatusId,
                        principalTable: "EntrancePermissionsRequestStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EntrancePermissionsRequestCheckingTimes",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    RequestId = table.Column<Guid>(nullable: false),
                    CheckInTime = table.Column<DateTime>(nullable: true),
                    CheckOutTime = table.Column<DateTime>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrancePermissionsRequestCheckingTimes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntrancePermissionsRequestCheckingTimes_EntrancePermissionsRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "EntrancePermissionsRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntrancePermissionsRequestCheckingTimes_RequestId",
                table: "EntrancePermissionsRequestCheckingTimes",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_EntrancePermissionsRequests_StatusId",
                table: "EntrancePermissionsRequests",
                column: "StatusId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EntrancePermissionsRequestCheckingTimes");

            migrationBuilder.DropTable(
                name: "EntrancePermissionsRequests");

            migrationBuilder.DropTable(
                name: "EntrancePermissionsRequestStatus");
        }
    }
}
