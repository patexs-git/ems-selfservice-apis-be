using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingOncodesPRPO : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("36100da9-8217-4469-9ef1-3768eb2f552c"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { " 1 الموافقة على طلب الشراء", "PR Approver 1" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("373a52a3-121b-46e8-8612-b801e1f6c4c3"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مالك البيانات المعين", "Assigned Data Owner" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48ee75d2-5720-494b-ae67-c986b5e2ef65"),
                column: "NameAr",
                value: "التحليلات المتقدمة");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cea0cb15-cc0b-40dc-812d-fef45e9ebe02"),
                column: "NameAr",
                value: "الإدارة القانونية");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e0bfe794-4762-44ad-8212-f51933fea146"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مكتب البيانات", "Data office" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("c692acc9-0446-472f-8c33-0baecb1d9b75"), "أخصائي أول تخطيط المشتريات", "Procurement Planning Senior Specialist", "ProcurementPlanningSeniorSpecialist" },
                    { new Guid("19a1dd77-9dae-4b24-bcb0-f8ae2753d93b"), "مجمع إدارة الأسطول", "The Pool of Fleet Management", "FleetManagement" },
                    { new Guid("b4582e29-8f31-47fd-b503-28112126e3d1"), " 6 الموافقة على أمر الشراء", "PO Approver 6", "POApprover6" },
                    { new Guid("0bfdecbf-85c6-4c4e-8650-2c43169ac123"), " 5 الموافقة على أمر الشراء", "PO Approver 5", "POApprover5" },
                    { new Guid("cd0d18b8-896e-4327-9e9d-d4cc3f0b042c"), " 4 الموافقة على أمر الشراء", "PO Approver 4", "POApprover4" },
                    { new Guid("2012413a-3534-4d06-9dd3-957f83549549"), " 2 الموافقة على أمر الشراء", "PO Approver 2", "POApprover2" },
                    { new Guid("1b19dbb6-51d2-401e-85b7-afbcdcb8f0e8"), " 1 الموافقة على أمر الشراء", "PO Approver 1", "POApprover" },
                    { new Guid("4a8bf2f3-c5ef-42cc-89e6-ef3d5e104e67"), " 6 الموافقة على طلب الشراء", "PR Approver 6", "PRApprover6" },
                    { new Guid("0734a936-2e96-43ba-825e-26787c1de035"), " 5 الموافقة على طلب الشراء", "PR Approver 5", "PRApprover5" },
                    { new Guid("5193a193-cccf-4931-bd66-52498d985f49"), " 4 الموافقة على طلب الشراء", "PR Approver 4", "PRApprover4" },
                    { new Guid("964e179f-cb6e-4d80-b816-e1a1d3fff05b"), " 3 الموافقة على طلب الشراء", "PR Approver 3", "PRApprover3" },
                    { new Guid("af489200-dcc0-4ca7-ac43-3c602a7b5880"), " 3 الموافقة على أمر الشراء", "PO Approver 3", "POApprover3" },
                    { new Guid("5d95102b-e442-4a16-8d1c-347df1c7a389"), " 2 الموافقة على طلب الشراء", "PR Approver 2", "PRApprover2" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0734a936-2e96-43ba-825e-26787c1de035"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0bfdecbf-85c6-4c4e-8650-2c43169ac123"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("19a1dd77-9dae-4b24-bcb0-f8ae2753d93b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1b19dbb6-51d2-401e-85b7-afbcdcb8f0e8"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2012413a-3534-4d06-9dd3-957f83549549"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4a8bf2f3-c5ef-42cc-89e6-ef3d5e104e67"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5193a193-cccf-4931-bd66-52498d985f49"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5d95102b-e442-4a16-8d1c-347df1c7a389"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("964e179f-cb6e-4d80-b816-e1a1d3fff05b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("af489200-dcc0-4ca7-ac43-3c602a7b5880"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b4582e29-8f31-47fd-b503-28112126e3d1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c692acc9-0446-472f-8c33-0baecb1d9b75"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cd0d18b8-896e-4327-9e9d-d4cc3f0b042c"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("36100da9-8217-4469-9ef1-3768eb2f552c"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الموافقة على طلب الشراء", "PR Approver" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("373a52a3-121b-46e8-8612-b801e1f6c4c3"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مالك البيانات", "Data Owner" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48ee75d2-5720-494b-ae67-c986b5e2ef65"),
                column: "NameAr",
                value: "تحليلات متقدمة");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cea0cb15-cc0b-40dc-812d-fef45e9ebe02"),
                column: "NameAr",
                value: "قسم قانوني");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e0bfe794-4762-44ad-8212-f51933fea146"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مسؤول البيانات", "Data Officer" });
        }
    }
}
