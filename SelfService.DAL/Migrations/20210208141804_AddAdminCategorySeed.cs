using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddAdminCategorySeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "ImageUrl", "ModifiedById", "ModifiedByName", "ModifiedDate", "NameAr", "NameEn", "ParentId" },
                values: new object[] { new Guid("8e225b9f-28ef-414f-9d64-187e46911b1b"), null, null, null, null, null, null, null, "الإداره", "Administration", null });

            migrationBuilder.InsertData(
                table: "ServiceTypes",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("5ba3c61b-a194-40dd-9926-36bbfd904154"), "Admin" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "ImageUrl", "ModifiedById", "ModifiedByName", "ModifiedDate", "NameAr", "NameEn", "ParentId" },
                values: new object[] { new Guid("9d791467-799c-4134-804a-139484645ec0"), null, null, null, null, null, null, null, "الإداره", "Admin", new Guid("8e225b9f-28ef-414f-9d64-187e46911b1b") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("9d791467-799c-4134-804a-139484645ec0"));

            migrationBuilder.DeleteData(
                table: "ServiceTypes",
                keyColumn: "Id",
                keyValue: new Guid("5ba3c61b-a194-40dd-9926-36bbfd904154"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8e225b9f-28ef-414f-9d64-187e46911b1b"));
        }
    }
}
