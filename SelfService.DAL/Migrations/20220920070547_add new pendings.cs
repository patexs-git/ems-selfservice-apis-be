using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("aff3670d-bc18-4378-80c3-bce16e8eb492"),
                column: "NameEn",
                value: "HC Framework Specialist");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("8335e108-5d82-4472-958b-0d9cd8de85b6"), "وكيل المحافظ", "Deputy Governor", "DeputyGoverner" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8335e108-5d82-4472-958b-0d9cd8de85b6"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("aff3670d-bc18-4378-80c3-bce16e8eb492"),
                column: "NameEn",
                value: "HC Program Specialist");
        }
    }
}
