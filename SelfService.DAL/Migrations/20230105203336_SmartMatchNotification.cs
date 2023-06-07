using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SmartMatchNotification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "ScoringEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "ScoringEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "ScoringEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "ScoringEngineConfigurations",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "ScoringEngineConfigurations",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SmartJobMatchingNotificationsConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DiwanInbox = table.Column<bool>(nullable: false),
                    Email = table.Column<bool>(nullable: false),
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
                    table.PrimaryKey("PK_SmartJobMatchingNotificationsConfigurations", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SmartJobMatchingNotificationsConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "ScoringEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "ScoringEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "ScoringEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "ScoringEngineConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "ScoringEngineConfigurations");
        }
    }
}
