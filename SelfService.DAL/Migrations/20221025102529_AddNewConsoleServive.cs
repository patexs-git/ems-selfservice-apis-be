using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewConsoleServive : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ConsoleGroups",
                columns: new[] { "Id", "Code", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { new Guid("ee72b1ba-c47c-47ea-9c7a-10959d31c5ab"), "CPUSectionhead", "رئيس قسم المعالجة المركزية", "CPU Section Head" },
                    { new Guid("00b059de-d4c2-4407-83e7-04a35f8f8873"), "CPUDirector", "مدير المعالجة المركزية", "CPU Director" },
                    { new Guid("b7ebd89f-a885-4229-bd6d-d8b81f334c11"), "AssetManagementGroup", "إدارة أصول البنية التحتية", "Infrastructure Asset Management" },
                    { new Guid("3160583c-ad01-475f-bfed-5d94521ccbac"), "AssetDeliveryGroup", "عمليات التقنية - تسليم الأصول", "IT Operation – Asset Delivery" }
                });

            migrationBuilder.InsertData(
                table: "ConsoleServices",
                columns: new[] { "Id", "NameAr", "NameEn" },
                values: new object[] { new Guid("1a0914ac-079a-43dc-9dc2-ffcf6b61022b"), "طلب الاجهزة", "Device Request" });

            migrationBuilder.InsertData(
                table: "ConsoleServiceGroup",
                columns: new[] { "Id", "ConsoleGroupId", "ConsoleServiceId" },
                values: new object[,]
                {
                    { new Guid("6ee4fe78-3d89-40ff-aa8f-c1f7b5a0c696"), new Guid("ee72b1ba-c47c-47ea-9c7a-10959d31c5ab"), new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b88e5f3") },
                    { new Guid("96eea0f8-70fc-413d-bbf3-76f531f1b84a"), new Guid("00b059de-d4c2-4407-83e7-04a35f8f8873"), new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b88e5f3") },
                    { new Guid("d2b39720-b2dc-4bc7-a214-12608a09e74b"), new Guid("b7ebd89f-a885-4229-bd6d-d8b81f334c11"), new Guid("1a0914ac-079a-43dc-9dc2-ffcf6b61022b") },
                    { new Guid("9a6533af-1937-42d8-94fb-1dc70621477f"), new Guid("3160583c-ad01-475f-bfed-5d94521ccbac"), new Guid("1a0914ac-079a-43dc-9dc2-ffcf6b61022b") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ConsoleServiceGroup",
                keyColumn: "Id",
                keyValue: new Guid("6ee4fe78-3d89-40ff-aa8f-c1f7b5a0c696"));

            migrationBuilder.DeleteData(
                table: "ConsoleServiceGroup",
                keyColumn: "Id",
                keyValue: new Guid("96eea0f8-70fc-413d-bbf3-76f531f1b84a"));

            migrationBuilder.DeleteData(
                table: "ConsoleServiceGroup",
                keyColumn: "Id",
                keyValue: new Guid("9a6533af-1937-42d8-94fb-1dc70621477f"));

            migrationBuilder.DeleteData(
                table: "ConsoleServiceGroup",
                keyColumn: "Id",
                keyValue: new Guid("d2b39720-b2dc-4bc7-a214-12608a09e74b"));

            migrationBuilder.DeleteData(
                table: "ConsoleGroups",
                keyColumn: "Id",
                keyValue: new Guid("00b059de-d4c2-4407-83e7-04a35f8f8873"));

            migrationBuilder.DeleteData(
                table: "ConsoleGroups",
                keyColumn: "Id",
                keyValue: new Guid("3160583c-ad01-475f-bfed-5d94521ccbac"));

            migrationBuilder.DeleteData(
                table: "ConsoleGroups",
                keyColumn: "Id",
                keyValue: new Guid("b7ebd89f-a885-4229-bd6d-d8b81f334c11"));

            migrationBuilder.DeleteData(
                table: "ConsoleGroups",
                keyColumn: "Id",
                keyValue: new Guid("ee72b1ba-c47c-47ea-9c7a-10959d31c5ab"));

            migrationBuilder.DeleteData(
                table: "ConsoleServices",
                keyColumn: "Id",
                keyValue: new Guid("1a0914ac-079a-43dc-9dc2-ffcf6b61022b"));
        }
    }
}
