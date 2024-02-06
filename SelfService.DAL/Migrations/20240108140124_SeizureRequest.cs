using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SeizureRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SeizureRequest",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestId = table.Column<Guid>(nullable: false),
                    PendingOnId = table.Column<Guid>(nullable: false),
                    RequesterEmail = table.Column<string>(nullable: true),
                    RequesterName = table.Column<string>(nullable: true),
                    HijriDate = table.Column<string>(nullable: true),
                    Date = table.Column<DateTime>(nullable: false),
                    ReportDate = table.Column<DateTime>(nullable: false),
                    MainViolationType = table.Column<string>(nullable: true),
                    SecondaryViolationType = table.Column<string>(nullable: true),
                    SeizureCategory = table.Column<string>(nullable: true),
                    ContainProhibitedItems = table.Column<string>(nullable: true),
                    SeizureReportNumber = table.Column<string>(nullable: true),
                    SeizureSpecialNumber = table.Column<string>(nullable: true),
                    PortName = table.Column<string>(nullable: true),
                    ReasonForSeizure = table.Column<string>(nullable: true),
                    TransportationMethod = table.Column<string>(nullable: true),
                    SeizureIncidentDescription = table.Column<string>(nullable: true),
                    SeizureReportType = table.Column<string>(nullable: true),
                    ViolationAmount = table.Column<decimal>(nullable: false),
                    SadadAmount = table.Column<decimal>(nullable: false),
                    SadadConfirmation = table.Column<string>(nullable: true),
                    CommercialFraudViolation = table.Column<decimal>(nullable: false),
                    PortReward = table.Column<decimal>(nullable: false),
                    CustomsFundReward = table.Column<decimal>(nullable: false),
                    TotalReward = table.Column<decimal>(nullable: false),
                    TotalUpdatedReward = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeizureRequest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InsideOfficer",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    SeizureRequestId = table.Column<Guid>(nullable: false),
                    EmployeeId = table.Column<string>(nullable: true),
                    UserName = table.Column<string>(nullable: true),
                    EmployeeName = table.Column<string>(nullable: true),
                    NationalID = table.Column<string>(nullable: true),
                    JobRole = table.Column<string>(nullable: true),
                    RoleInSeizure = table.Column<string>(nullable: true),
                    Department = table.Column<string>(nullable: true),
                    Reward = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsideOfficer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InsideOfficer_SeizureRequest_SeizureRequestId",
                        column: x => x.SeizureRequestId,
                        principalTable: "SeizureRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OutsideOfficer",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    SeizureRequestId = table.Column<Guid>(nullable: false),
                    ReporterName = table.Column<string>(nullable: true),
                    IqamaNumber = table.Column<string>(nullable: true),
                    RoleInSeizure = table.Column<string>(nullable: true),
                    IbanNumber = table.Column<string>(nullable: true),
                    PlaceOfWork = table.Column<string>(nullable: true),
                    Reward = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutsideOfficer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OutsideOfficer_SeizureRequest_SeizureRequestId",
                        column: x => x.SeizureRequestId,
                        principalTable: "SeizureRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SeizureCategory",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    SeizureRequestId = table.Column<Guid>(nullable: false),
                    SeizureMainCategory = table.Column<string>(nullable: true),
                    SeizureSubCategory = table.Column<string>(nullable: true),
                    Quantity = table.Column<decimal>(nullable: false),
                    Unit = table.Column<string>(nullable: true),
                    SellingPrice = table.Column<decimal>(nullable: false),
                    Reward = table.Column<decimal>(nullable: false),
                    UpdatedReward = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeizureCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeizureCategory_SeizureRequest_SeizureRequestId",
                        column: x => x.SeizureRequestId,
                        principalTable: "SeizureRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InsideOfficer_SeizureRequestId",
                table: "InsideOfficer",
                column: "SeizureRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_OutsideOfficer_SeizureRequestId",
                table: "OutsideOfficer",
                column: "SeizureRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SeizureCategory_SeizureRequestId",
                table: "SeizureCategory",
                column: "SeizureRequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InsideOfficer");

            migrationBuilder.DropTable(
                name: "OutsideOfficer");

            migrationBuilder.DropTable(
                name: "SeizureCategory");

            migrationBuilder.DropTable(
                name: "SeizureRequest");
        }
    }
}
