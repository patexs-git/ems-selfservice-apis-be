using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Add_EMStempAssignmentRequests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMSTempAssignmentRequestsDashboards",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestId = table.Column<Guid>(nullable: true),
                    RequestNo = table.Column<string>(nullable: true),
                    RequestDate = table.Column<DateTime>(nullable: true),
                    statusId = table.Column<int>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    EmployeeId = table.Column<int>(nullable: true),
                    EmployeeName = table.Column<string>(nullable: true),
                    EnrollDate = table.Column<DateTime>(nullable: true),
                    CurrentDepartment = table.Column<string>(nullable: true),
                    CurrentSection = table.Column<string>(nullable: true),
                    CurrentLocation = table.Column<string>(nullable: true),
                    CurrentLineManager = table.Column<string>(nullable: true),
                    CurrentJobCode = table.Column<string>(nullable: true),
                    UpComingDepartment = table.Column<string>(nullable: true),
                    UpComingSection = table.Column<string>(nullable: true),
                    FromDate = table.Column<DateTime>(nullable: true),
                    ToDate = table.Column<DateTime>(nullable: true),
                    Justification = table.Column<string>(nullable: true),
                    RequesterLastUpdateDate = table.Column<DateTime>(nullable: true),
                    RequesterManagerActionEn = table.Column<string>(nullable: true),
                    RequesterManagerActionAr = table.Column<string>(nullable: true),
                    RequesterManagerActionDate = table.Column<DateTime>(nullable: true),
                    RequesterManagerActionNote = table.Column<string>(nullable: true),
                    FutureManagerActionEn = table.Column<string>(nullable: true),
                    FutureManagerActionAr = table.Column<string>(nullable: true),
                    FutureManagerActionDate = table.Column<DateTime>(nullable: true),
                    FutureManagerActionNote = table.Column<string>(nullable: true),
                    SecondManagerActionEn = table.Column<string>(nullable: true),
                    SecondManagerActionAr = table.Column<string>(nullable: true),
                    SecondManagerActionDate = table.Column<DateTime>(nullable: true),
                    SecondManagerActionNote = table.Column<string>(nullable: true),
                    PortManagerActionEn = table.Column<string>(nullable: true),
                    PortManagerActionAr = table.Column<string>(nullable: true),
                    PortManagerActionDate = table.Column<DateTime>(nullable: true),
                    PortManagerActionNote = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSTempAssignmentRequestsDashboards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSTempAssignmentRequestsDashboards_RequestStatuses_statusId",
                        column: x => x.statusId,
                        principalTable: "RequestStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EMSTempAssignmentRequestsDashboards_statusId",
                table: "EMSTempAssignmentRequestsDashboards",
                column: "statusId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSTempAssignmentRequestsDashboards");
        }
    }
}
