using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddAdminDashboardRequestTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminDashboardRequest",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    AgencyKey = table.Column<string>(nullable: true),
                    AgencyName = table.Column<string>(nullable: true),
                    TobTitle = table.Column<string>(nullable: true),
                    RequesterName = table.Column<string>(nullable: true),
                    CurrentLocationKey = table.Column<string>(nullable: true),
                    CurrentLocationName = table.Column<string>(nullable: true),
                    DesiredLocationKey = table.Column<string>(nullable: true),
                    DesiredLocationName = table.Column<string>(nullable: true),
                    TypeKey = table.Column<string>(nullable: true),
                    TypeName = table.Column<string>(nullable: true),
                    CategoryKey = table.Column<string>(nullable: true),
                    CategoryName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminDashboardRequest", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminDashboardRequest");
        }
    }
}
