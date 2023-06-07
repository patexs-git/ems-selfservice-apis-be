using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingInespectionAndControlOfficers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("eb78c17a-ca90-406a-8f29-92c38ce415f7"), "مجموعة التفتيش و المراقبة", "Inespection And Control Group", "InespectionAndControlOfficers" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eb78c17a-ca90-406a-8f29-92c38ce415f7"));
        }
    }
}
