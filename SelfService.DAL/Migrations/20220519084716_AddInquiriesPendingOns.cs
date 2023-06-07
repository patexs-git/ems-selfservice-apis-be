using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddInquiriesPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("4e6b1b3b-9904-4642-95e4-c93dab167ab5"), "Certificates and Letters", "استغسار الشهادات و الخطابات", "CertificatesInquiry" },
                    { new Guid("264f5a36-6104-4525-8889-e919a15c8cf2"), "End of Service", "استغسار نهايه الخدمه", "EndServiceInquiry" },
                    { new Guid("3a3d8265-9b9c-4bf9-bdf2-1939c1867c54"), "Expatriate Services", "استفسار الإجراءات الحكومية", "ExpatriateInquiry" },
                    { new Guid("e79cf852-5d76-4e8e-a81e-af5245fb903f"), "Sakani Support", "استفسار دعم التمويل السكني", "SakaniSupportInquiry" },
                    { new Guid("1b1c2420-a432-499c-94bc-85555cf2cc36"), "HR Call Center", "استفسار برنامج الادخار", "SavingsProgInquiry" },
                    { new Guid("7ce0fac9-c22a-488a-82e1-c29db5ab68e3"), "Transfer Employees", "استفسار تحول رأس المال البشري", "TransfreEmpInquiry" },
                    { new Guid("8f728474-f68d-4042-b5f9-c0dbbd247d19"), "Performance Appraisal Inquiry", "استفسار نظام إدارة الأداء", "PerAppraisalInquiry" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1b1c2420-a432-499c-94bc-85555cf2cc36"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("264f5a36-6104-4525-8889-e919a15c8cf2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3a3d8265-9b9c-4bf9-bdf2-1939c1867c54"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4e6b1b3b-9904-4642-95e4-c93dab167ab5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ce0fac9-c22a-488a-82e1-c29db5ab68e3"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8f728474-f68d-4042-b5f9-c0dbbd247d19"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e79cf852-5d76-4e8e-a81e-af5245fb903f"));
        }
    }
}
