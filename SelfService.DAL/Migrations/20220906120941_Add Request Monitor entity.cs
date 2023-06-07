using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRequestMonitorentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RequestsMonitor",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestOrder = table.Column<string>(nullable: true),
                    RequestId = table.Column<Guid>(nullable: false),
                    Status = table.Column<string>(nullable: true),
                    NumberOfRetry = table.Column<int>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: true),
                    ModifiDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestsMonitor", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RequestsMonitor");
        }
    }
}
