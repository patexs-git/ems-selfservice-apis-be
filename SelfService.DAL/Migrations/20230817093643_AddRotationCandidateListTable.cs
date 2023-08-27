using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRotationCandidateListTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmsRotationCandidates",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestOrder = table.Column<string>(nullable: true),
                    EmployeeId = table.Column<string>(nullable: true),
                    EmployeeName = table.Column<string>(nullable: true),
                    SectorId = table.Column<int>(nullable: false),
                    SectorNameAr = table.Column<string>(nullable: true),
                    SectorNameEn = table.Column<string>(nullable: true),
                    GeneralDepartmentId = table.Column<int>(nullable: false),
                    GeneralDepartmentNameAr = table.Column<string>(nullable: true),
                    GeneralDepartmentNameEn = table.Column<string>(nullable: true),
                    DepartmentId = table.Column<int>(nullable: false),
                    DepartmentNameAr = table.Column<string>(nullable: true),
                    DepartmentNameEn = table.Column<string>(nullable: true),
                    DevisionId = table.Column<int>(nullable: false),
                    DevisionNameAr = table.Column<string>(nullable: true),
                    DevisionNameEn = table.Column<string>(nullable: true),
                    UnitId = table.Column<int>(nullable: false),
                    UnitNameAr = table.Column<string>(nullable: true),
                    UnitNameEn = table.Column<string>(nullable: true),
                    FuturePortId = table.Column<int>(nullable: false),
                    FuturePortNameAr = table.Column<string>(nullable: true),
                    FuturePortNameEn = table.Column<string>(nullable: true),
                    EffectiveDate = table.Column<DateTime>(nullable: true),
                    ReasonOfUpdate = table.Column<string>(nullable: true),
                    FutureManagerId = table.Column<int>(nullable: false),
                    FutureManagerNameAr = table.Column<string>(nullable: true),
                    FutureManagerNameEn = table.Column<string>(nullable: true),
                    PreferedPort = table.Column<bool>(nullable: false),
                    CompensationData = table.Column<string>(nullable: true),
                    HRData = table.Column<string>(nullable: true),
                    CompensationUser = table.Column<string>(nullable: true),
                    HRBPUser = table.Column<string>(nullable: true),
                    IsAdded = table.Column<bool>(nullable: false),
                    IsRemoved = table.Column<bool>(nullable: false),
                    IsExempt = table.Column<bool>(nullable: false),
                    JobId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmsRotationCandidates", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmsRotationCandidates");
        }
    }
}
