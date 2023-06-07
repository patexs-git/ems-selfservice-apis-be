using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateResubmitWithUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("a585c16d-5d98-4da0-a57d-842958ffb7d3"),
                columns: new[] { "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "LabelAr", "LabelEn", "Name" },
                values: new object[] { "UPDATED", "تم تعديله", "Updated", "PRIMARY", "تم تعديله", "Updated", "Updated" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("a585c16d-5d98-4da0-a57d-842958ffb7d3"),
                columns: new[] { "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "LabelAr", "LabelEn", "Name" },
                values: new object[] { "RESUBMIT", "إعاده الطلب", "Resubmit", "SECONDARY", "إعاده الطلب", "Resubmit", "Resubmit" });
        }
    }
}
