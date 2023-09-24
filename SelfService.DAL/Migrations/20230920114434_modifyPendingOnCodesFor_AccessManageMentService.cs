using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class modifyPendingOnCodesFor_AccessManageMentService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("24fe2d72-05df-40a5-a628-2295148979ab"),
                column: "NameAr",
                value: "مالك تطبيق تكنولوجيا المعلومات");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("24fe2d72-05df-40a5-a628-2295148979ab"),
                column: "NameAr",
                value: "صاحب تطبيق تكنولوجيا المعلومات");
        }
    }
}
