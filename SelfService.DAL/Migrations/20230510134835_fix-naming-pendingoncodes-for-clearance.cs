using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class fixnamingpendingoncodesforclearance : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("453b9020-f301-46b3-a924-f531f7ab4d8d"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إدارة أمن تكنولوجيا المعلومات", "IT Clearance - Security" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9a9d5e21-e72b-484f-8ca3-0642f82e6d83"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إدارة الشبكات", "IT Clearance - Network" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b8fcad6b-a7d0-4760-933d-10bac1c7ee13"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إدارة الاصول", "IT Clearance - Asset Management" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dd1a53ee-5053-458e-a631-6b5326783a58"),
                column: "PendingOnCode",
                value: "EndServiceTime");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("453b9020-f301-46b3-a924-f531f7ab4d8d"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إدارة التقنية", "IT Clearance group" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9a9d5e21-e72b-484f-8ca3-0642f82e6d83"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إدارة التقنية", "IT Clearance group" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b8fcad6b-a7d0-4760-933d-10bac1c7ee13"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إدارة التقنية", "IT Clearance group" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dd1a53ee-5053-458e-a631-6b5326783a58"),
                column: "PendingOnCode",
                value: "EndServiceTeam");
        }
    }
}
