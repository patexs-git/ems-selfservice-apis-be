using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewRequestCategorySeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "ImageUrl", "NameAr", "NameEn", "ParentId" },
                values: new object[] { new Guid("9b1a9a96-1257-4565-af4c-394b4382fd9e"), null, "طلبات جديدة", "New Requests", new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("9b1a9a96-1257-4565-af4c-394b4382fd9e"));
        }
    }
}
