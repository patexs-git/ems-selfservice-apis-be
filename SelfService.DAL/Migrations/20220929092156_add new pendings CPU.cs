using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendingsCPU : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("882b5e87-6596-4e76-875c-9e861cbf0217"),
                columns: new[] { "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { "مجموعة القيود", "Entries Group", "EntriesOfficers" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("1630cd96-d0d3-4eab-a621-959942ddb292"), "رئيس قسم المعالجة المركزية", "CPU Section Head", "CPUSectionHead" },
                    { new Guid("4ce17201-19bd-4abc-895b-7c7786d4917a"), "مدير المعالجة المركزية", "CPU Director", "CPUDirector" },
                    { new Guid("71bb1d1e-ba65-4052-b945-ab939d32cf76"), "المدير المباشر لـفريق معالجة الطلبات  1", "Direct Manager Order processing team 1", "DirectManagerInsertCancelWarrantPool1" },
                    { new Guid("35edd3af-0be5-441e-945d-cfc258d05f74"), "المدير المباشر لـفريق معالجة الطلبات  1", "Direct Manager Order processing team 2", "DirectManagerInsertCancelWarrantPool2" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1630cd96-d0d3-4eab-a621-959942ddb292"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("35edd3af-0be5-441e-945d-cfc258d05f74"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4ce17201-19bd-4abc-895b-7c7786d4917a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("71bb1d1e-ba65-4052-b945-ab939d32cf76"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("882b5e87-6596-4e76-875c-9e861cbf0217"),
                columns: new[] { "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { "فريق معالجة الطلبات 2", "Order processing team 2", "ToBeDeleted" });
        }
    }
}
