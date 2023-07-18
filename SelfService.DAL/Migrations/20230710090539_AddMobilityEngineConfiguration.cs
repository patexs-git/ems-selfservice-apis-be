using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddMobilityEngineConfiguration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MobilityEngineConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    PositionTitle = table.Column<bool>(nullable: false),
                    MobilityIndex = table.Column<bool>(nullable: false),
                    Grade = table.Column<bool>(nullable: false),
                    LimitNoOfEmployeesPerDepartment = table.Column<bool>(nullable: false),
                    Department = table.Column<bool>(nullable: false),
                    DummyDemographics = table.Column<bool>(nullable: false),
                    EmployeeCurrentPort = table.Column<bool>(nullable: false),
                    PreviousEmpViolationAtDestinationPort = table.Column<bool>(nullable: false),
                    EmpPreferredPort = table.Column<bool>(nullable: false),
                    PortCPriority = table.Column<bool>(nullable: false),
                    EmpExemptedFromRotation = table.Column<bool>(nullable: false),
                    LimitOnNoOfSwapsPerEmp = table.Column<bool>(nullable: false),
                    MaxNoOfSwapsPerEmp = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobilityEngineConfigurations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "MobilityEngineConfigurations",
                columns: new[] { "Id", "Department", "DummyDemographics", "EmpExemptedFromRotation", "EmpPreferredPort", "EmployeeCurrentPort", "Grade", "LimitNoOfEmployeesPerDepartment", "LimitOnNoOfSwapsPerEmp", "MaxNoOfSwapsPerEmp", "MobilityIndex", "PortCPriority", "PositionTitle", "PreviousEmpViolationAtDestinationPort" },
                values: new object[] { new Guid("6b66d5ea-6ca7-4375-8828-d944579df410"), false, true, false, true, false, true, true, true, 3, true, true, false, false });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MobilityEngineConfigurations");
        }
    }
}
