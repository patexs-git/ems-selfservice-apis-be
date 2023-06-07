using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateActionsNamesREJECTED_STARTING_WORK : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "لم تتم مباشرة العمل", "لم تتم مباشرة العمل" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "لم تتم مباشرةالعمل", "لم تتم مباشرةالعمل" });
        }
    }
}
