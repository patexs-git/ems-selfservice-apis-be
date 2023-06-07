using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewRequestsPendingOnBusinessUnitManager : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5df6b0df-ab38-4b45-ab13-4a81297ee523"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2da562e0-adca-4493-8f2e-a73370bd90dd"),
                column: "NameAr",
                value: "مسئول استقطاب الكفاءات و المهارات");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("8ba696b4-db9c-4354-a679-35f3f91e16dc"), "مدير القطاع", "Business Unit Manager", "BusinessUnitManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8ba696b4-db9c-4354-a679-35f3f91e16dc"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2da562e0-adca-4493-8f2e-a73370bd90dd"),
                column: "NameAr",
                value: "قسم اكتساب المواهب");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("5df6b0df-ab38-4b45-ab13-4a81297ee523"), "مسئول استقطاب الكفاءات و المهارات", "Talent Acquisition Officer", "TalentAcquisitionOfficer" });
        }
    }
}
