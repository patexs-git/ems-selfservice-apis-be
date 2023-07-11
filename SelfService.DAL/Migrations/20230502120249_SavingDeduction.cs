using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SavingDeduction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SavingDeductions",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    SubmitionDate = table.Column<DateTime>(nullable: false),
                    CompletionDate = table.Column<DateTime>(nullable: false),
                    EmployeeId = table.Column<string>(nullable: true),
                    EmployeeName = table.Column<string>(nullable: true),
                    EmployeeDepartment = table.Column<string>(nullable: true),
                    EmployeeJobTitle = table.Column<string>(nullable: true),
                    RequestId = table.Column<Guid>(nullable: false),
                    MasterRequestStatus = table.Column<int>(nullable: true),
                    LastEffectiveDate = table.Column<DateTime>(nullable: true),
                    EffectiveDate = table.Column<DateTime>(nullable: false),
                    RatioPercentage = table.Column<int>(nullable: false),
                    LastRatioPercentage = table.Column<int>(nullable: true),
                    InvestType = table.Column<int>(nullable: false),
                    RequestStatus = table.Column<int>(nullable: false),
                    WithdrawReason = table.Column<string>(nullable: true),
                    WithdrawTerminationDate = table.Column<DateTime>(nullable: true),
                    WithdrawDeductionEndDate = table.Column<DateTime>(nullable: true),
                    TemporaryStopDate = table.Column<DateTime>(nullable: true),
                    TemporaryStopdeductionDate = table.Column<DateTime>(nullable: true),
                    TemporaryStopdeductionEndDate = table.Column<DateTime>(nullable: true),
                    TemporaryStopMonthsNumber = table.Column<int>(nullable: true),
                    LasActionRequestId = table.Column<string>(nullable: true),
                    LasActionUpdateDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavingDeductions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SavingDeductions_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SavingDeductionActions",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    SavingDeductionId = table.Column<Guid>(nullable: false),
                    SubmitionDate = table.Column<DateTime>(nullable: false),
                    CompletionDate = table.Column<DateTime>(nullable: false),
                    RequestId = table.Column<Guid>(nullable: false),
                    RequestType = table.Column<int>(nullable: false),
                    EffectiveDate = table.Column<DateTime>(nullable: false),
                    RatioPercentage = table.Column<int>(nullable: false),
                    RequestStatus = table.Column<int>(nullable: false, defaultValue: 11),
                    WithdrawReason = table.Column<string>(nullable: true),
                    WithdrawTerminationDate = table.Column<DateTime>(nullable: true),
                    WithdrawDeductionEndDate = table.Column<DateTime>(nullable: true),
                    TemporaryStopDate = table.Column<DateTime>(nullable: true),
                    TemporaryStopdeductionDate = table.Column<DateTime>(nullable: true),
                    TemporaryStopdeductionEndDate = table.Column<DateTime>(nullable: true),
                    TemporaryStopMonthsNumber = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavingDeductionActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SavingDeductionActions_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SavingDeductionActions_SavingDeductions_SavingDeductionId",
                        column: x => x.SavingDeductionId,
                        principalTable: "SavingDeductions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SavingDeductionActions_RequestId",
                table: "SavingDeductionActions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SavingDeductionActions_SavingDeductionId",
                table: "SavingDeductionActions",
                column: "SavingDeductionId");

            migrationBuilder.CreateIndex(
                name: "IX_SavingDeductions_RequestId",
                table: "SavingDeductions",
                column: "RequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SavingDeductionActions");

            migrationBuilder.DropTable(
                name: "SavingDeductions");
        }
    }
}
