using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangePropertiesNamesandTypesinEntrancePermissionRequests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CardNumber",
                table: "EntrancePermissionsRequests");

            migrationBuilder.DropColumn(
                name: "VisDateTimeFrom",
                table: "EntrancePermissionsRequests");

            migrationBuilder.AlterColumn<string>(
                name: "VisitTime",
                table: "EntrancePermissionsRequests",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "NumberOfDays",
                table: "EntrancePermissionsRequests",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VisitDateTimeFrom",
                table: "EntrancePermissionsRequests",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CardNumber",
                table: "EntrancePermissionsRequestCheckingTimes",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumberOfDays",
                table: "EntrancePermissionsRequests");

            migrationBuilder.DropColumn(
                name: "VisitDateTimeFrom",
                table: "EntrancePermissionsRequests");

            migrationBuilder.DropColumn(
                name: "CardNumber",
                table: "EntrancePermissionsRequestCheckingTimes");

            migrationBuilder.AlterColumn<DateTime>(
                name: "VisitTime",
                table: "EntrancePermissionsRequests",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardNumber",
                table: "EntrancePermissionsRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VisDateTimeFrom",
                table: "EntrancePermissionsRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
