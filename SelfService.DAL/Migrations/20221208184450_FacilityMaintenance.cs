using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class FacilityMaintenance : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("bce16678-e57a-4d9e-a7bf-66efb4bd39dc"), "وحدة صيانة المرافق", "Facility Maintenance Unit", "FacilityMaintenanceUnit" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("db0fe1e8-1bb0-4a85-81c3-09022700b797"), "مشرف المنشأة", "Facility supervisor", "FacilitySupervisor" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bce16678-e57a-4d9e-a7bf-66efb4bd39dc"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("db0fe1e8-1bb0-4a85-81c3-09022700b797"));
        }
    }
}
