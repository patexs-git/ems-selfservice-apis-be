using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateActionCOMPLETE : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"),
                column: "ActionTakenLabelAr",
                value: "إكمال الطلب");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"),
                column: "ActionTakenLabelAr",
                value: "اكتمل الطلب");
        }
    }
}
