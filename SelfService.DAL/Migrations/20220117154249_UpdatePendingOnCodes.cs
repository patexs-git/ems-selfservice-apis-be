using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdatePendingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("17e7da4d-7513-45cd-9e24-20e4ee7d70d6"),
                column: "PendingOnCode",
                value: "AdministrationManagerOfEmployeesServices");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("52bd7a9c-d058-4d97-ab76-85ef55cf7ca1"),
                column: "PendingOnCode",
                value: "DeputyOfHumanCapital");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("17e7da4d-7513-45cd-9e24-20e4ee7d70d6"),
                column: "PendingOnCode",
                value: "AdminMngrEmpServices");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("52bd7a9c-d058-4d97-ab76-85ef55cf7ca1"),
                column: "PendingOnCode",
                value: "DeputyHumanCapital");
        }
    }
}
