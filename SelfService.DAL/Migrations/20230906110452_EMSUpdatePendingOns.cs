using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSUpdatePendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6153118e-33f3-456a-8bdd-210d506c754d"),
                column: "NameAr",
                value: "نائب المحافظ");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1fb0c7e-e7d7-4e1e-885c-171149b1b1dc"),
                column: "NameAr",
                value: "المدير العام للمواهب والأداء");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6153118e-33f3-456a-8bdd-210d506c754d"),
                column: "NameAr",
                value: "Deputy Governor HR");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1fb0c7e-e7d7-4e1e-885c-171149b1b1dc"),
                column: "NameAr",
                value: "GM of Talent & Performance");
        }
    }
}
