using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class CreateEMSGeneralConfigurationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMSGeneralConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    MinGrade = table.Column<int>(nullable: false),
                    MaxNoAssignmentsPerYear = table.Column<int>(nullable: false),
                    NoDaysBeforeEnd = table.Column<int>(nullable: false),
                    MaxPercentagePerDept = table.Column<int>(nullable: false),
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
                    table.PrimaryKey("PK_EMSGeneralConfigurations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "EMSGeneralConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "IsDeleted", "MaxNoAssignmentsPerYear", "MaxPercentagePerDept", "MinGrade", "ModifiedById", "ModifiedByName", "ModifiedDate", "NoDaysBeforeEnd" },
                values: new object[] { new Guid("795753f0-7909-452b-af93-9be9e411c308"), null, null, null, false, 3, 3, 15, null, null, null, 3 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSGeneralConfigurations");
        }
    }
}
