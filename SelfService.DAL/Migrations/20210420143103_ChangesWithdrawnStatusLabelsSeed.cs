using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangesWithdrawnStatusLabelsSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("0f098953-4b91-4f0f-a71f-4a0b9bb0c263"),
                column: "ActionTakenLabelAr",
                value: "مٌلغى");

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 12,
                column: "NameAr",
                value: "مٌلغى");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("0f098953-4b91-4f0f-a71f-4a0b9bb0c263"),
                column: "ActionTakenLabelAr",
                value: "تم إلغاء الطلب");

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 12,
                column: "NameAr",
                value: "ملغى");
        }
    }
}
