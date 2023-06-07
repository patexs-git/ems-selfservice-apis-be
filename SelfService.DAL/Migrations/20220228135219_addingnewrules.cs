using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addingnewrules : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("790aff74-77a7-4c2f-a271-6be2ca27fb84"), "موظف دعم العمليات الجمركية", "Customs Operation Support Employee", "CustomsOpSupportEmployee" },
                    { new Guid("6ac796b1-25cd-44dd-bf37-111107545820"), "مشرف دعم العمليات الجمركية", "Customs Operation Support Supervisor", "CustomsOpSupportSupervisor" },
                    { new Guid("2c6f24ec-b1a2-4cc9-90e5-9720f478e34a"), "المدير المباشر الحالي", "Current Direct Manager", "CurrentDM" },
                    { new Guid("57b2b9c2-dcd6-4bba-842f-49a8c658c271"), "المدير العام الحالي", "Current General Manager", "CurrentGM" },
                    { new Guid("95772509-c7ac-47fe-9770-a677c33dbeff"), "المدير المباشر المستقبلي", "Future Direct Manager", "FutureDM" },
                    { new Guid("ab9600f2-7a64-4b55-9d32-5eadcbc6c72a"), "الوكيل الحالي للموظف", "Current Deputy of Employee", "CurrentDeputyOfEmployee" },
                    { new Guid("8826b38b-6266-401b-99bb-bea161cbbe39"), "الوكيل المستقبلي للموظف", "Future Deputy of Employee", "FutureDeputyOfEmployee" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2c6f24ec-b1a2-4cc9-90e5-9720f478e34a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("57b2b9c2-dcd6-4bba-842f-49a8c658c271"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6ac796b1-25cd-44dd-bf37-111107545820"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("790aff74-77a7-4c2f-a271-6be2ca27fb84"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8826b38b-6266-401b-99bb-bea161cbbe39"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("95772509-c7ac-47fe-9770-a677c33dbeff"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ab9600f2-7a64-4b55-9d32-5eadcbc6c72a"));
        }
    }
}
