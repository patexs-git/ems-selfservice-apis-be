using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class newpendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("c374e42a-1969-47f3-8e61-ddc85c19da13"), "موظف عمليات معاون مخضرم", "Seasoned Operations Associate Officer", "SeasonedOperationsAssociateOfficer" },
                    { new Guid("3bc55004-ea44-4be5-8053-e142a53f1586"), "نائب المحافظ للعمليات", "Vice Governor of Operations", "ViceGovernorOfOperations" },
                    { new Guid("b2a2b5c0-bcdc-4462-a408-94f4f1ce860a"), "نائب المحافظ لتقنية المعلومات والرقمنة", "Vice Governor for IT & Digitization", "ViceGovernorITDigitization" },
                    { new Guid("17452894-ff76-4826-9efd-d3856f33ac43"), "نائب المحافظ للإتصالات والتوعية", "Deputy Governor of Communications & Awareness", "DeputyGovernorCommAwareness" },
                    { new Guid("b6da68fd-3ea9-48c9-a6b0-69c78261801b"), "مدير ذكاء الأعمال", "BI Manager", "BIManager" },
                    { new Guid("0caee1c1-885f-4c56-8872-10fe8ff30c27"), "مدير إدارة الإصدار", "Release Management Director", "ReleaseManagementDirector" },
                    { new Guid("5adbebb4-d0fe-4818-b1d9-84af5e3bf861"), "مدير الأنظمة وقواعد البيانات", "Systems & Database Director", "SystemsDatabaseDirector" },
                    { new Guid("69bba6b3-3970-4c10-91db-bf9cd747221e"), "موظف إدارة الإصدار", "Release Management Officer", "ReleaseManageOfficer" },
                    { new Guid("689b7593-c18c-4e31-9dca-4eef05437191"), "موظف الأنظمة وقواعد البيانات", "Systems & Database Officer", "SystemDatabaseOfficer" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0caee1c1-885f-4c56-8872-10fe8ff30c27"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("17452894-ff76-4826-9efd-d3856f33ac43"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3bc55004-ea44-4be5-8053-e142a53f1586"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5adbebb4-d0fe-4818-b1d9-84af5e3bf861"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("689b7593-c18c-4e31-9dca-4eef05437191"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("69bba6b3-3970-4c10-91db-bf9cd747221e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b2a2b5c0-bcdc-4462-a408-94f4f1ce860a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b6da68fd-3ea9-48c9-a6b0-69c78261801b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c374e42a-1969-47f3-8e61-ddc85c19da13"));
        }
    }
}
