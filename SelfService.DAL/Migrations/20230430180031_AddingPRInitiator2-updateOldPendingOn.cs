using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddingPRInitiator2updateOldPendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("82ada782-0071-4f84-8938-10fc013a05db"),
                column: "NameAr",
                value: "تجربة الموظف");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("b2869ee7-8288-4a69-8f7c-4d2c8c485e5e"), "متطلب الشراء ٢", "Assigned PR Initiator 2", "PRInitiator2" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b2869ee7-8288-4a69-8f7c-4d2c8c485e5e"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("82ada782-0071-4f84-8938-10fc013a05db"),
                column: "NameAr",
                value: "خبرة الموظف");
        }
    }
}
