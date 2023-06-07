using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateActionsNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Rejected Starting Work", "Rejected Starting Work", "Rejected Starting Work" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("e279eb14-1149-4e72-bacd-72f6b3c5f1ac"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Approved Starting Work", "Approved Starting Work", "Approved Starting Work" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "RejectedStartingWork", "RejectedStartingWork", "RejectedStartingWork" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("e279eb14-1149-4e72-bacd-72f6b3c5f1ac"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "ApprovedStartingWork", "ApprovedStartingWork", "ApprovedStartingWork" });
        }
    }
}
