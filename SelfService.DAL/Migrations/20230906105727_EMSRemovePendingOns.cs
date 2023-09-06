using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSRemovePendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("882ea42e-1881-4b1d-b191-94124088eb11"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cea4d476-1b17-4f47-b088-94f4ae71b3c9"));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("882ea42e-1881-4b1d-b191-94124088eb11"), "المدير العام للمواهب والأداء", "GM of Talent & Performance", "EMSGMTalentManagementAndPerformance" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("cea4d476-1b17-4f47-b088-94f4ae71b3c9"), "نائب المحافظ", "Deputy Governor HR", "EMSDeputyGovernorHR" });
        }
    }
}
