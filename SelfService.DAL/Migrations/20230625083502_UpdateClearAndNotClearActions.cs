using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateClearAndNotClearActions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("29209be5-164c-4af3-9624-628176b62680"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "لائق", "لائق" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3ad1b789-fe2e-4b0f-b3a0-85a47f9b1065"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "غير لائق", "غير لائق" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("29209be5-164c-4af3-9624-628176b62680"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "نظيف", "نظيف" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3ad1b789-fe2e-4b0f-b3a0-85a47f9b1065"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "غير نظيف", "غير نظيف" });
        }
    }
}
