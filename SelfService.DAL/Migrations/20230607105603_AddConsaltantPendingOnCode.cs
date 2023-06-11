using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddConsaltantPendingOnCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("0036850c-741f-42cf-bb96-56c64a0aade6"), "مستشار", "Consultant", "Consultant" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0036850c-741f-42cf-bb96-56c64a0aade6"));
        }
    }
}
