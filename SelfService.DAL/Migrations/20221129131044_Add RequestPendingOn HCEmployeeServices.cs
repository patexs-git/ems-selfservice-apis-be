using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRequestPendingOnHCEmployeeServices : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("69323f4a-5d62-4fc0-b108-b5e0a0311333"), "خدمات الموظفين لرأس المال البشري", "HC Employee Services", "HCEmployeeServices" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("69323f4a-5d62-4fc0-b108-b5e0a0311333"));
        }
    }
}
