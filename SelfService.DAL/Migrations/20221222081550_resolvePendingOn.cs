using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class resolvePendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("721aaa37-77aa-4e5f-a6f2-c0c7f6f9e5a4"),
                column: "NameAr",
                value: "رأس المال البشري");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ec3640f-770d-49a1-bab0-74906572956b"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "اخصائي تجربة العميل", "Customer Experience Specialist" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("87a0da30-91a0-4fe2-a8f1-0aec3988c2ec"),
                column: "NameAr",
                value: "ادارة التواصل الداخلي");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d96ec9b1-f526-45f7-8776-e5fab999fef9"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "اخصائي مراقبة وضمان الجودة", "Monitoring and Qualit Control Specialist" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("5b60c169-cf73-4ba2-8fff-e68cdb2d07f3"), "مدير عام", "General Manager", "GM" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5b60c169-cf73-4ba2-8fff-e68cdb2d07f3"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("721aaa37-77aa-4e5f-a6f2-c0c7f6f9e5a4"),
                column: "NameAr",
                value: "عمليات الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ec3640f-770d-49a1-bab0-74906572956b"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مراقب مساعد المراقبة والجودة مختص", "Seasoned Monitoring & Quality Associate Controller" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("87a0da30-91a0-4fe2-a8f1-0aec3988c2ec"),
                column: "NameAr",
                value: "إدارة الإتصال الداخلي");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d96ec9b1-f526-45f7-8776-e5fab999fef9"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مراقب أول المراقبة والجودة", "Monitoring & Quality Senior Controller" });
        }
    }
}
