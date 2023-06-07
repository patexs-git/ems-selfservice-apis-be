using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateActionNamesReconfirmLables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d98e589962"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Return the request to direct manager to reconfirm the work starting", "Return the request to direct manager to reconfirm the work starting", "Return the request to direct manager to reconfirm the work starting" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d98e589962"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Reconfirm", "Reconfirm", "Reconfirm" });
        }
    }
}
