using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateActionNameRejectStartingWork : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Reject Starting Work", "Reject Starting Work", "Reject Starting Work" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Rejected Starting Work", "Rejected Starting Work", "Rejected Starting Work" });
        }
    }
}
