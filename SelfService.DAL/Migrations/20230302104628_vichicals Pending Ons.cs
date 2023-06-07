using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class vichicalsPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("1c38b3fa-f528-4812-8271-6c19a718bdb1"), "أخصائي إدارة المرافق", "Facilities Management Specialist", "FacilitiesManagementSpecialist" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("cf02d673-1d0c-4ca6-ae18-abdbc1c4eb1f"), "إدارة الممتلكات", "Properties Management", "PropertiesManagement" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("7a787a3e-a280-4bd8-9a98-aead93d29cdf"), "إدارة الأمن والسلامة", "Safety & Security Management", "SafetyAndSecurityManagement" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1c38b3fa-f528-4812-8271-6c19a718bdb1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7a787a3e-a280-4bd8-9a98-aead93d29cdf"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cf02d673-1d0c-4ca6-ae18-abdbc1c4eb1f"));
        }
    }
}
