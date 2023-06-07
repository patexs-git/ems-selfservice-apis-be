using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateRequestPendingOnSeeds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("6e882764-d246-47cc-af7e-93d71dee7092"), "موظف رأس المال البشري", "Human Capital User", "HCJobDesc" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("13fdb744-f066-4677-9b15-b5f53e846067"), "موظف رأس المال البشري", "Human Capital User", "HCPositionStruct" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("de716f79-cda9-4893-b90b-3ec30d5401d9"), "فريق خدمات رأس المال البشري", "HR Team", "HRContinueEducation" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("13fdb744-f066-4677-9b15-b5f53e846067"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6e882764-d246-47cc-af7e-93d71dee7092"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("de716f79-cda9-4893-b90b-3ec30d5401d9"));
        }
    }
}
