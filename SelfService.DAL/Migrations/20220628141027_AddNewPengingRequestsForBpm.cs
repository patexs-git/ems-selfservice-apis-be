using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewPengingRequestsForBpm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("3e78429e-7197-4653-add3-c8a1a2f0336d"), "إدارة الفوائد", "Benefit Administration", "BenefitAdministration" },
                    { new Guid("919c5ecb-a729-4799-9e68-359c49a8ae6e"), "ممثل الـAP", "AP Representative", "APRepresentative" },
                    { new Guid("674a3f48-6ae8-4307-93fa-4cbc82ec56bb"), "سكرتير القسم", "Department Secretary", "DepartmentSecretary" },
                    { new Guid("c2dc5c7e-1564-4b7e-babb-0bf35fd89a45"), "وكيل القسم", "Department Deputy", "DepartmentDeputy" },
                    { new Guid("fb7af601-97a5-4239-aeb1-0b2169c80d7e"), "مستخدم معين", "Assignee User", "AssigneeUser" },
                    { new Guid("6acfa027-7b9d-4b23-b6c7-322d01b3d09c"), "محاسب", "Accountant", "Accountant" },
                    { new Guid("d1e16688-40cc-48b6-85e0-f332fb51e4c2"), "تجمع الخزينة", "Treasury Pool", "TreasuryPool" },
                    { new Guid("b3c8c3fd-f21a-4db3-9842-61f8829b79d8"), "الموافق الأول", "First Approver", "FirstApprover" },
                    { new Guid("bd03d9e4-b439-473b-bfa4-c102828931b3"), "الموافق الثاني", "Second Approver", "SecondApprover" },
                    { new Guid("65faaa11-b64a-4ded-a282-5e7b5a7ef098"), "وكيل الخزانة", "Treasury Agent", "TreasuryAgent" },
                    { new Guid("0bb7c803-dc8b-4999-9f7d-420c1d30edc4"), "تجمع الأرشيف", "Archive Pool", "ArchivePool" },
                    { new Guid("2f1579bb-66ee-48c5-a7ba-29eecd91780b"), "سكرتير الـCFO", "CFO Secretary", "CFOSecretary" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0bb7c803-dc8b-4999-9f7d-420c1d30edc4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2f1579bb-66ee-48c5-a7ba-29eecd91780b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3e78429e-7197-4653-add3-c8a1a2f0336d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("65faaa11-b64a-4ded-a282-5e7b5a7ef098"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("674a3f48-6ae8-4307-93fa-4cbc82ec56bb"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6acfa027-7b9d-4b23-b6c7-322d01b3d09c"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("919c5ecb-a729-4799-9e68-359c49a8ae6e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b3c8c3fd-f21a-4db3-9842-61f8829b79d8"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bd03d9e4-b439-473b-bfa4-c102828931b3"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c2dc5c7e-1564-4b7e-babb-0bf35fd89a45"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1e16688-40cc-48b6-85e0-f332fb51e4c2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("fb7af601-97a5-4239-aeb1-0b2169c80d7e"));
        }
    }
}
