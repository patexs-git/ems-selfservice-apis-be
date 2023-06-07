using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewPendingOnHR_Quarantine_Leave : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("58cd87f4-719f-4a6c-9989-4b2eef89069c"), "مسؤل إجازات الحجر الصحي", "HR Quarantine Leave", "HR_Quarantine_Leave" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("58cd87f4-719f-4a6c-9989-4b2eef89069c"));
        }
    }
}
