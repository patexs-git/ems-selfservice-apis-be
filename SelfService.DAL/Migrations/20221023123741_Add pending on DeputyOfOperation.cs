using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddpendingonDeputyOfOperation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("afc71d30-c3c6-4e63-927d-59a0c8842e67"), "وكيل العمليات", "Deputy Of Operation", "DeputyOfOperation" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("b55c9b9c-b601-4ab3-bb2e-6ee5a09d4f23"), "مدير القسم", "Section Head", "SectionHead" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("afc71d30-c3c6-4e63-927d-59a0c8842e67"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b55c9b9c-b601-4ab3-bb2e-6ee5a09d4f23"));
        }
    }
}
