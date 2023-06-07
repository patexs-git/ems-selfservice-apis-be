using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpending_Ons : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ae059932-ad54-48a4-a83a-26aceaed8206"),
                column: "NameEn",
                value: "HC Framework  Manager");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1d24e4d-0f59-4f51-bea8-7212697e92c3"),
                column: "NameEn",
                value: "HC Framework Analyst");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("b9396776-5821-4e84-bd1f-73cc6c75daa5"), "مدير إدارة الدين", "Debt Management Director", "DebtManagementDirector" },
                    { new Guid("750f112c-09bb-479b-96ac-8fd61d201ba7"), "مدير قسم التقسيط والضمانات", "Installments and Guarantees Manager", "InstallmentsGuaranteesManager" },
                    { new Guid("ffabf5db-edb2-4194-aee9-7ab04b2fda7c"), "مدير وحدة متابعة وتنفيذ الطلبات ", "Request Fulfillment Management Unit Head", "ReqFulfillMngmntUnitHead" },
                    { new Guid("c05e9d70-57ea-46eb-bd10-b4fe4fcf8cf4"), "المشرف", "Supervisor", "SeizuresSupervisor" },
                    { new Guid("29766fac-c256-4acb-b2d0-32e75008cb1f"), "المشرف", "Supervisor", "SuspensionOfServicesSupervisor" },
                    { new Guid("d89b8c94-4db6-497d-928a-298a6e2c9ea3"), "المشرف", "Supervisor", "InstallmentsSupervisor" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("29766fac-c256-4acb-b2d0-32e75008cb1f"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("750f112c-09bb-479b-96ac-8fd61d201ba7"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b9396776-5821-4e84-bd1f-73cc6c75daa5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c05e9d70-57ea-46eb-bd10-b4fe4fcf8cf4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d89b8c94-4db6-497d-928a-298a6e2c9ea3"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ffabf5db-edb2-4194-aee9-7ab04b2fda7c"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ae059932-ad54-48a4-a83a-26aceaed8206"),
                column: "NameEn",
                value: "HC Program Manager");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1d24e4d-0f59-4f51-bea8-7212697e92c3"),
                column: "NameEn",
                value: "HC Program Analyst");
        }
    }
}
