using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSMobilitEngineyConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DummyDemographics",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "LimitNoOfEmployeesPerDepartment",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "PortCPriority",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.AddColumn<int>(
                name: "AllowedDiffInGrade",
                table: "EMSMobilityEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DaysBeforeRotationEnd",
                table: "EMSMobilityEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExemptionPeriod",
                table: "EMSMobilityEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxPerDept",
                table: "EMSMobilityEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MinGrade",
                table: "EMSMobilityEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SheetId",
                table: "EMSMobilityEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SheetName",
                table: "EMSMobilityEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SheetUrl",
                table: "EMSMobilityEngineConfigurations",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EMSMobilityEngineViolations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EmployeeCode = table.Column<string>(nullable: true),
                    Port = table.Column<string>(nullable: true),
                    ViolationDate = table.Column<DateTime>(nullable: false),
                    MobilityEngineConfigurationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSMobilityEngineViolations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSMobilityEngineViolations_EMSMobilityEngineConfigurations_MobilityEngineConfigurationId",
                        column: x => x.MobilityEngineConfigurationId,
                        principalTable: "EMSMobilityEngineConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "EMSMobilityEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("6b66d5ea-6ca7-4375-8828-d944579df410"),
                columns: new[] { "ExemptionPeriod", "MaxPerDept", "MinGrade" },
                values: new object[] { 12, 10, "33" });

            migrationBuilder.CreateIndex(
                name: "IX_EMSMobilityEngineViolations_MobilityEngineConfigurationId",
                table: "EMSMobilityEngineViolations",
                column: "MobilityEngineConfigurationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSMobilityEngineViolations");

            migrationBuilder.DropColumn(
                name: "AllowedDiffInGrade",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "DaysBeforeRotationEnd",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "ExemptionPeriod",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "MaxPerDept",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "MinGrade",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "SheetId",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "SheetName",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "SheetUrl",
                table: "EMSMobilityEngineConfigurations");

            migrationBuilder.AddColumn<bool>(
                name: "DummyDemographics",
                table: "EMSMobilityEngineConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LimitNoOfEmployeesPerDepartment",
                table: "EMSMobilityEngineConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PortCPriority",
                table: "EMSMobilityEngineConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "EMSMobilityEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("6b66d5ea-6ca7-4375-8828-d944579df410"),
                columns: new[] { "DummyDemographics", "LimitNoOfEmployeesPerDepartment", "PortCPriority" },
                values: new object[] { true, true, true });
        }
    }
}
