using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdatePendingOnREQUESTERNameAr : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0c94d4dc-5d4c-45b0-9eb9-f942cb7801eb"),
                column: "NameAr",
                value: "الموظف");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0c94d4dc-5d4c-45b0-9eb9-f942cb7801eb"),
                column: "NameAr",
                value: "مقدم الطلب");
        }
    }
}
