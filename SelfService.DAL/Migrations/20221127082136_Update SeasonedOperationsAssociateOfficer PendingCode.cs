using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateSeasonedOperationsAssociateOfficerPendingCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c374e42a-1969-47f3-8e61-ddc85c19da13"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "موظف العمليات المركزية", "Central Operation Emp" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c374e42a-1969-47f3-8e61-ddc85c19da13"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "موظف عمليات معاون مخضرم", "Seasoned Operations Associate Officer" });
        }
    }
}
