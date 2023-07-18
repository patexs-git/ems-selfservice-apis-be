using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveGeneralConfiguration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GeneralConfiguration");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GeneralConfiguration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaxNoAssignmentsPerYear = table.Column<int>(type: "int", nullable: false),
                    MaxPercentagePerDept = table.Column<int>(type: "int", nullable: false),
                    MinGrade = table.Column<int>(type: "int", nullable: false),
                    NoDaysBeforeEnd = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralConfiguration", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "GeneralConfiguration",
                columns: new[] { "Id", "MaxNoAssignmentsPerYear", "MaxPercentagePerDept", "MinGrade", "NoDaysBeforeEnd" },
                values: new object[] { new Guid("795753f0-7909-452b-af93-9be9e411c308"), 3, 3, 15, 3 });
        }
    }
}
