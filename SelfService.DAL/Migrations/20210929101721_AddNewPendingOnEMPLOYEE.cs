using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewPendingOnEMPLOYEE : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0c94d4dc-5d4c-45b0-9eb9-f942cb7801eb"),
                column: "NameAr",
                value: "مقدم الطلب");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("d6c77166-02a5-4785-afb4-4ee0c63f2886"), "الموظف", "Employee", "EMPLOYEE" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d6c77166-02a5-4785-afb4-4ee0c63f2886"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0c94d4dc-5d4c-45b0-9eb9-f942cb7801eb"),
                column: "NameAr",
                value: "الموظف");
        }
    }
}
