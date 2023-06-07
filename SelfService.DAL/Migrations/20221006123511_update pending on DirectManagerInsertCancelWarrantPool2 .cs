using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatependingonDirectManagerInsertCancelWarrantPool2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("35edd3af-0be5-441e-945d-cfc258d05f74"),
                column: "NameAr",
                value: "المدير المباشر لـفريق معالجة الطلبات  2");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("35edd3af-0be5-441e-945d-cfc258d05f74"),
                column: "NameAr",
                value: "المدير المباشر لـفريق معالجة الطلبات  1");
        }
    }
}
