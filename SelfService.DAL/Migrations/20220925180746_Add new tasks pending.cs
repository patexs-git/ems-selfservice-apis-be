using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Addnewtaskspending : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("75dea6a5-97a1-42fa-851b-58c97a48af4e"), "فريق معالجة الطلبات 1", "Order processing team 1", "InsertCancelWarrantPool1" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("d23b9e50-6b95-4c5e-9215-64527d28d1d2"), "فريق معالجة الطلبات 2", "Order processing team 2", "InsertCancelWarrantPool2" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("75dea6a5-97a1-42fa-851b-58c97a48af4e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d23b9e50-6b95-4c5e-9215-64527d28d1d2"));
        }
    }
}
