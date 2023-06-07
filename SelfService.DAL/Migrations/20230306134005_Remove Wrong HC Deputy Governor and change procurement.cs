using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveWrongHCDeputyGovernorandchangeprocurement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b1bced69-2ffc-4dee-9ea2-012cf74bae5b"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("62568522-5e35-49dd-b5a2-6743f1b694ea"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المشتريات", "Procurement" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("62568522-5e35-49dd-b5a2-6743f1b694ea"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "موظف المشتريات", "Procurement Employee" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("b1bced69-2ffc-4dee-9ea2-012cf74bae5b"), "نائب المحافظ HC", "Deputy Governor HC", "HCDeputyGovernor" });
        }
    }
}
