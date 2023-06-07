using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewRequestsPendingOnTalentAcquisitionOfficer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("5df6b0df-ab38-4b45-ab13-4a81297ee523"), "مسئول استقطاب الكفاءات و المهارات", "Talent Acquisition Officer", "TalentAcquisitionOfficer" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5df6b0df-ab38-4b45-ab13-4a81297ee523"));
        }
    }
}
