using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatePendingMonitoringQCSeniorSpecialist : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ec3640f-770d-49a1-bab0-74906572956b"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير برامج التميز ومراقبة الجودة", "Excellence Programs & Quality Monitoring Director" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d96ec9b1-f526-45f7-8776-e5fab999fef9"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "أخصائي برامج التميز ومراقبة الجودة", "Excellence Programs & Quality Monitoring Specialist" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ec3640f-770d-49a1-bab0-74906572956b"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "اخصائي تجربة العميل", "Customer Experience Specialist" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d96ec9b1-f526-45f7-8776-e5fab999fef9"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "اخصائي مراقبة وضمان الجودة", "Monitoring and Quality Control Specialist" });
        }
    }
}
