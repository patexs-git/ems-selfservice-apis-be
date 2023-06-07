using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewRequestsPendingOnCenterOfExcellenceAndTalentAcquisitionOfficer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("c2004863-c438-4be7-811b-a839ca1acd6c"), "مركز التميز", "Center Of Excellence", "CenterOfExcellence" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("2da562e0-adca-4493-8f2e-a73370bd90dd"), "قسم اكتساب المواهب", "Talent Acquisition Officer", "TalentAcquisitionOfficer" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2da562e0-adca-4493-8f2e-a73370bd90dd"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c2004863-c438-4be7-811b-a839ca1acd6c"));
        }
    }
}
