using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateActionNamesApproveAndReject : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Work Not Started", "Work Not Started", "Work Not Started" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("e279eb14-1149-4e72-bacd-72f6b3c5f1ac"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Work Started", "Work Started", "Work Started" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Reject Starting Work", "Reject Starting Work", "Reject Starting Work" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("e279eb14-1149-4e72-bacd-72f6b3c5f1ac"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Approved Starting Work", "Approved Starting Work", "Approved Starting Work" });
        }
    }
}
