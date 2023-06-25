using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddTemporaryAssignmentConfigurationTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TemporaryAssignmentConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    MaxNumberOfTransfer = table.Column<int>(nullable: false),
                    MaxWorkDayOfTransfer = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemporaryAssignmentConfigurations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "TemporaryAssignmentConfigurations",
                columns: new[] { "Id", "MaxNumberOfTransfer", "MaxWorkDayOfTransfer" },
                values: new object[] { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"), 5, 7 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TemporaryAssignmentConfigurations");
        }
    }
}
