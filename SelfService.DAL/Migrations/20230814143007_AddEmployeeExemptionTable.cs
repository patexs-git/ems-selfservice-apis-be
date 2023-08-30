using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddEmployeeExemptionTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmployeeExemptionIds",
                table: "EMSRotationPlanPreparations",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmployeeExemptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    EmployeeId = table.Column<string>(nullable: true),
                    EmployeeNameEn = table.Column<string>(nullable: true),
                    EmployeeNameAr = table.Column<string>(nullable: true),
                    SectorId = table.Column<string>(nullable: true),
                    SectorNameEn = table.Column<string>(nullable: true),
                    SectorNameAr = table.Column<string>(nullable: true),
                    LocationId = table.Column<string>(nullable: true),
                    LocationNameEn = table.Column<string>(nullable: true),
                    LocationNameAr = table.Column<string>(nullable: true),
                    ExemptionEndDate = table.Column<DateTime>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeExemptions", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeExemptions");

            migrationBuilder.DropColumn(
                name: "EmployeeExemptionIds",
                table: "EMSRotationPlanPreparations");
        }
    }
}
