using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addNewPendingOnCodesFor_AccessManageMentService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("24fe2d72-05df-40a5-a628-2295148979ab"), "صاحب تطبيق تكنولوجيا المعلومات", "IT Application Owner", "ITApplicationOwnerSAS" },
                    { new Guid("52f825a9-3619-4a2f-a056-f59be056ae8a"), "الأمن السيبراني", "Cyber Security", "CyberSecuritySAS" },
                    { new Guid("2a1d6144-e2f3-47b1-b3a5-452550e14087"), "فريق التنفيذ", "Execution Team", "SASExecutionTeam" },
                    { new Guid("ed3c0b0e-0baa-49aa-8653-6b9674a83bd5"), "إدارة الوصول", "Access Management", "AccessManagementSAS" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("24fe2d72-05df-40a5-a628-2295148979ab"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2a1d6144-e2f3-47b1-b3a5-452550e14087"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("52f825a9-3619-4a2f-a056-f59be056ae8a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ed3c0b0e-0baa-49aa-8653-6b9674a83bd5"));
        }
    }
}
