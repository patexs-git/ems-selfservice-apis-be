using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSCandidatesRotationExtension : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMSCandidateRotationExtension",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EmployeeId = table.Column<string>(nullable: true),
                    EmployeeNameEn = table.Column<string>(nullable: true),
                    EmployeeNameAr = table.Column<string>(nullable: true),
                    ManagerId = table.Column<string>(nullable: true),
                    ManagerNameAr = table.Column<string>(nullable: true),
                    ManagerNameEn = table.Column<string>(nullable: true),
                    JobCode = table.Column<string>(nullable: true),
                    JobTitleAr = table.Column<string>(nullable: true),
                    JobTitleEn = table.Column<string>(nullable: true),
                    LocationId = table.Column<string>(nullable: true),
                    LocationAr = table.Column<string>(nullable: true),
                    LocationEn = table.Column<string>(nullable: true),
                    GovernorApprovalDate = table.Column<DateTime>(nullable: true),
                    EffectiveDate = table.Column<DateTime>(nullable: true),
                    TenureEndDate = table.Column<DateTime>(nullable: true),
                    IsDelete = table.Column<bool>(nullable: true),
                    IsExtended = table.Column<bool>(nullable: true),
                    RotationPeriodType = table.Column<string>(nullable: true),
                    ExtensionNotificationDate = table.Column<DateTime>(nullable: true),
                    EMSRotationRequestId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSCandidateRotationExtension", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSCandidateRotationExtension_EMSRotationRequests_EMSRotationRequestId",
                        column: x => x.EMSRotationRequestId,
                        principalTable: "EMSRotationRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EMSCandidateRotationExtension_EMSRotationRequestId",
                table: "EMSCandidateRotationExtension",
                column: "EMSRotationRequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSCandidateRotationExtension");
        }
    }
}
