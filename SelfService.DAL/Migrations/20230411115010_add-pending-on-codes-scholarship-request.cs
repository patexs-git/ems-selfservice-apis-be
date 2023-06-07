using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingoncodesscholarshiprequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("d8dd7cb3-aa8b-4128-8fe5-b5b9b8042e28"), "Graduate and Interns Training Officer", "Graduate and Interns Training Officer", "GraduateandInternsTrainingOfficer" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("091e898e-bf12-487e-bae0-d78b870cc969"), "Graduate and Interns Training Director", "Graduate and Interns Training Director", "GraduateandInternsTrainingDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("b504c2f2-c46d-48dd-9c51-59f5e942bd90"), "ZATCA Academy General Manager", "ZATCA Academy General Manager", "ZATCAAcademyGeneralManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("091e898e-bf12-487e-bae0-d78b870cc969"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b504c2f2-c46d-48dd-9c51-59f5e942bd90"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d8dd7cb3-aa8b-4128-8fe5-b5b9b8042e28"));
        }
    }
}
