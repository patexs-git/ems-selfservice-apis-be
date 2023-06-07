using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateCategoriesAndActionSeeds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("a37bf511-fa29-4dc1-acc4-b62d7fdf63f6"),
                columns: new[] { "LabelEn", "StyleCode" },
                values: new object[] { "Close", "GRAY" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("89cdc913-10c7-494f-bc92-c3982fabbf82"),
                column: "NameEn",
                value: "IT Report Issue");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("99be2f6f-8d08-491f-8dca-523db1e2df4f"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "خدمات الموارد البشرية", "HR Services" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("9b1a9a96-1257-4565-af4c-394b4382fd9e"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "طلب خدمة جديدة", " IT New Request" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("9d791467-799c-4134-804a-139484645ec0"),
                column: "NameAr",
                value: "الخدمات العامة");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1"),
                column: "NameAr",
                value: "خدمات الدعم الفني");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("a37bf511-fa29-4dc1-acc4-b62d7fdf63f6"),
                columns: new[] { "LabelEn", "StyleCode" },
                values: new object[] { "Reopen", "GREEN" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("89cdc913-10c7-494f-bc92-c3982fabbf82"),
                column: "NameEn",
                value: "Report Issues");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("99be2f6f-8d08-491f-8dca-523db1e2df4f"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الشهادات والخطابات", "Letters and Certificates" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("9b1a9a96-1257-4565-af4c-394b4382fd9e"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "طلبات جديدة", "New Requests" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("9d791467-799c-4134-804a-139484645ec0"),
                column: "NameAr",
                value: "الإدارة");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1"),
                column: "NameAr",
                value: "الدعم الفني");
        }
    }
}
