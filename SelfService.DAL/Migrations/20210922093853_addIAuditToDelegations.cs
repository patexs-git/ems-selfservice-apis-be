using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addIAuditToDelegations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Delegations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "Delegations",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Delegations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "Delegations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "Delegations",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Delegations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Delegations");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "Delegations");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Delegations");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "Delegations");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "Delegations");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Delegations");
        }
    }
}
