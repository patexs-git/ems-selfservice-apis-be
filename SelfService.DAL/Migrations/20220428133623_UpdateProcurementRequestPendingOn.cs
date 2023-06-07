using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateProcurementRequestPendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("62568522-5e35-49dd-b5a2-6743f1b694ea"),
                column: "NameAr",
                value: "موظف المشتريات");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("62568522-5e35-49dd-b5a2-6743f1b694ea"),
                column: "NameAr",
                value: "موظف التحصيل");
        }
    }
}
