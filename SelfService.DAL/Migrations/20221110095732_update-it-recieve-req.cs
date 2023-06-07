using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateitrecievereq : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "ITReceiveRequestConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "ITReceiveRequestConfigurations");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ITReceiveRequestConfigurations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ITReceiveRequestConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "ITReceiveRequestConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "ITReceiveRequestConfigurations");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "ITReceiveRequestConfigurations");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "OnboardingChecklistConfigurations",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "ITReceiveRequestConfigurations",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "HandoverChecklistConfigurations",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "OnboardingChecklistConfigurations",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "ITReceiveRequestConfigurations",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldDefaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "ITReceiveRequestConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "ITReceiveRequestConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ITReceiveRequestConfigurations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ITReceiveRequestConfigurations",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "ITReceiveRequestConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "ITReceiveRequestConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "ITReceiveRequestConfigurations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "HandoverChecklistConfigurations",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldDefaultValueSql: "NEWID()");
        }
    }
}
