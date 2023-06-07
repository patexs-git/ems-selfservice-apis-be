using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateGCTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("05883fab-5ead-47ee-8c56-9ee8b9d3de65"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "فريق الامتثال والحوكمة", "G & C Team (Level1) - Pool" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("6adc378e-c43e-4e45-a795-fb4961b1d47b"), "مدير المسؤولية الاجتماعية للشركات", "Corporate Social Responsibility Director", "CorporateSocialResponsibilityDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("7f089300-72c7-4ec4-9f60-f87688cc91eb"), "مسؤول التدريب", "LMS Group", "LMSGroupProCert" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6adc378e-c43e-4e45-a795-fb4961b1d47b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7f089300-72c7-4ec4-9f60-f87688cc91eb"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("05883fab-5ead-47ee-8c56-9ee8b9d3de65"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الفريق", "GC Team" });
        }
    }
}
