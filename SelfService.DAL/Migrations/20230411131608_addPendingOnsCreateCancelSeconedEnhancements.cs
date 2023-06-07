using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addPendingOnsCreateCancelSeconedEnhancements : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("75dea6a5-97a1-42fa-851b-58c97a48af4e"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "فريق معالجة الطلبات فوري 1", "Order processing team immediate 1" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d23b9e50-6b95-4c5e-9215-64527d28d1d2"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "فريق مراجعة الطلبات )غير فوري +الغاء( 2", "Reviewing team (Not immediate + Cancel) 2" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("00efdbb8-578a-4f47-af0b-7459544f9ba9"), ")فوري( فريق مراجعة الطلبات", "Reviewing team (Immediate)", "FawrySecondPool" },
                    { new Guid("6030d52f-a8b4-437d-a476-23b8330cb236"), "فريق مراجعة الطلبات )غير فوري +الغاء(", "Reviewing team (Not immediate + Cancel)", "NotFawrySecondPool" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("00efdbb8-578a-4f47-af0b-7459544f9ba9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6030d52f-a8b4-437d-a476-23b8330cb236"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("75dea6a5-97a1-42fa-851b-58c97a48af4e"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "فريق معالجة الطلبات 1", "Order processing team 1" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d23b9e50-6b95-4c5e-9215-64527d28d1d2"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "فريق معالجة الطلبات 2", "Order processing team 2" });
        }
    }
}
