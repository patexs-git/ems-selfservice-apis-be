using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddAuditColumnsToUserFavoriteServiceEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "UserFavoriteService",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "UserFavoriteService",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "UserFavoriteService",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "UserFavoriteService",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "UserFavoriteService",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "UserFavoriteService",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "UserFavoriteService");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "UserFavoriteService");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "UserFavoriteService");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "UserFavoriteService");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "UserFavoriteService");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "UserFavoriteService");
        }
    }
}
