using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addRotationCandidateOriginalTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmsRotationCandidates");

            migrationBuilder.CreateTable(
                name: "EmsRotationCandidatesDestintaion",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestOrder = table.Column<string>(nullable: true),
                    EmployeeId = table.Column<string>(nullable: true),
                    EmployeeName = table.Column<string>(nullable: true),
                    SectorId = table.Column<string>(nullable: true),
                    SectorNameAr = table.Column<string>(nullable: true),
                    SectorNameEn = table.Column<string>(nullable: true),
                    GeneralDepartmentId = table.Column<string>(nullable: true),
                    GeneralDepartmentNameAr = table.Column<string>(nullable: true),
                    GeneralDepartmentNameEn = table.Column<string>(nullable: true),
                    DepartmentId = table.Column<string>(nullable: true),
                    DepartmentNameAr = table.Column<string>(nullable: true),
                    DepartmentNameEn = table.Column<string>(nullable: true),
                    DevisionId = table.Column<string>(nullable: true),
                    DevisionNameAr = table.Column<string>(nullable: true),
                    DevisionNameEn = table.Column<string>(nullable: true),
                    UnitId = table.Column<string>(nullable: true),
                    UnitNameAr = table.Column<string>(nullable: true),
                    UnitNameEn = table.Column<string>(nullable: true),
                    FuturePortId = table.Column<string>(nullable: true),
                    FuturePortNameAr = table.Column<string>(nullable: true),
                    FuturePortNameEn = table.Column<string>(nullable: true),
                    EffectiveDate = table.Column<DateTime>(nullable: true),
                    ReasonOfUpdate = table.Column<string>(nullable: true),
                    FutureManagerId = table.Column<string>(nullable: true),
                    FutureManagerNameAr = table.Column<string>(nullable: true),
                    FutureManagerNameEn = table.Column<string>(nullable: true),
                    PreferedPort = table.Column<bool>(nullable: false),
                    CompensationData = table.Column<string>(nullable: true),
                    HRData = table.Column<string>(nullable: true),
                    CompensationUser = table.Column<string>(nullable: true),
                    HRBPUser = table.Column<string>(nullable: true),
                    IsAdded = table.Column<bool>(nullable: true),
                    IsRemoved = table.Column<bool>(nullable: true),
                    IsExempt = table.Column<bool>(nullable: true),
                    JobId = table.Column<string>(nullable: true),
                    JobNameAr = table.Column<string>(nullable: true),
                    JobNameEn = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmsRotationCandidatesDestintaion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmsRotationCandidatesOriginal",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestOrder = table.Column<string>(nullable: true),
                    EmployeeId = table.Column<string>(nullable: true),
                    EmployeeName = table.Column<string>(nullable: true),
                    SectorId = table.Column<string>(nullable: true),
                    SectorNameAr = table.Column<string>(nullable: true),
                    SectorNameEn = table.Column<string>(nullable: true),
                    GeneralDepartmentId = table.Column<string>(nullable: true),
                    GeneralDepartmentNameAr = table.Column<string>(nullable: true),
                    GeneralDepartmentNameEn = table.Column<string>(nullable: true),
                    DepartmentId = table.Column<string>(nullable: true),
                    DepartmentNameAr = table.Column<string>(nullable: true),
                    DepartmentNameEn = table.Column<string>(nullable: true),
                    DevisionId = table.Column<string>(nullable: true),
                    DevisionNameAr = table.Column<string>(nullable: true),
                    DevisionNameEn = table.Column<string>(nullable: true),
                    UnitId = table.Column<string>(nullable: true),
                    UnitNameAr = table.Column<string>(nullable: true),
                    UnitNameEn = table.Column<string>(nullable: true),
                    FuturePortId = table.Column<string>(nullable: true),
                    FuturePortNameAr = table.Column<string>(nullable: true),
                    FuturePortNameEn = table.Column<string>(nullable: true),
                    ReasonOfUpdate = table.Column<string>(nullable: true),
                    FutureManagerId = table.Column<string>(nullable: true),
                    FutureManagerNameAr = table.Column<string>(nullable: true),
                    FutureManagerNameEn = table.Column<string>(nullable: true),
                    PreferedPort = table.Column<bool>(nullable: false),
                    CompensationUser = table.Column<string>(nullable: true),
                    HRBPUser = table.Column<string>(nullable: true),
                    JobId = table.Column<string>(nullable: true),
                    JobNameAr = table.Column<string>(nullable: true),
                    JobNameEn = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmsRotationCandidatesOriginal", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropTable(
                name: "EmsRotationCandidatesOriginal");

            migrationBuilder.CreateTable(
                name: "EmsRotationCandidates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompensationData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompensationUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    DepartmentNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DevisionId = table.Column<int>(type: "int", nullable: false),
                    DevisionNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DevisionNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmployeeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FutureManagerId = table.Column<int>(type: "int", nullable: true),
                    FutureManagerNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FutureManagerNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FuturePortId = table.Column<int>(type: "int", nullable: false),
                    FuturePortNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FuturePortNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneralDepartmentId = table.Column<int>(type: "int", nullable: false),
                    GeneralDepartmentNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneralDepartmentNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HRBPUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HRData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAdded = table.Column<bool>(type: "bit", nullable: true),
                    IsExempt = table.Column<bool>(type: "bit", nullable: true),
                    IsRemoved = table.Column<bool>(type: "bit", nullable: true),
                    JobId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreferedPort = table.Column<bool>(type: "bit", nullable: false),
                    ReasonOfUpdate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestOrder = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectorId = table.Column<int>(type: "int", nullable: false),
                    SectorNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectorNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnitId = table.Column<int>(type: "int", nullable: false),
                    UnitNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnitNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmsRotationCandidates", x => x.Id);
                });
        }
    }
}
