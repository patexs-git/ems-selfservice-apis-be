using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class translatependingOncodesscholarshiprequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("091e898e-bf12-487e-bae0-d78b870cc969"),
                column: "NameAr",
                value: "مدير إدارة تدريب الخريجين والمتدربين");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b504c2f2-c46d-48dd-9c51-59f5e942bd90"),
                column: "NameAr",
                value: "مدير عام أكاديمية الزكاة والضريبة والجمارك");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d8dd7cb3-aa8b-4128-8fe5-b5b9b8042e28"),
                column: "NameAr",
                value: "أخصائي تدريب الخريجين والمتدربين");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("091e898e-bf12-487e-bae0-d78b870cc969"),
                column: "NameAr",
                value: "Graduate and Interns Training Director");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b504c2f2-c46d-48dd-9c51-59f5e942bd90"),
                column: "NameAr",
                value: "ZATCA Academy General Manager");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d8dd7cb3-aa8b-4128-8fe5-b5b9b8042e28"),
                column: "NameAr",
                value: "Graduate and Interns Training Officer");
        }
    }
}
