using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class create_BusinessOwnersBasedOnImpactedApps_tbl_for_NewInitialRequest_service : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BusinessOwnersBasedOnImpactedApps",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ImpactedAppKey = table.Column<string>(nullable: true),
                    BusinessOwners = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessOwnersBasedOnImpactedApps", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusinessOwnersBasedOnImpactedApps");
        }
    }
}
