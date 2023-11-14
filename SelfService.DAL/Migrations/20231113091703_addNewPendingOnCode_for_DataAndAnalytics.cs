using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addNewPendingOnCode_for_DataAndAnalytics : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("2aafa6e9-8d2b-4949-a325-4ca65ad27f74"), "التحليلات المتقدمة", "Advanced analytics", "AdvanceAnalytics" },
                    { new Guid("51c68a85-6bba-4b21-87c5-33c1cea3dfe9"), "مالك البيانات", "Assignee User", "AssigneeUserDataAnalytics" },
                    { new Guid("dd82f9dc-73ac-4bb4-89bb-0a6ff59bc6fb"), "مكتب إدارة البيانات", "Data Management Office", "DataManagementOffice" },
                    { new Guid("909bd810-b80d-420e-9303-4d0a4e672a77"), "دعم إتخاذ القرار ورؤى البيانات", "Decision support and data insights", "DecisionSupportAndDataInsights" },
                    { new Guid("f113e4dc-b21e-4828-996a-e521beb5f917"), "التحليلات", "Analytics", "Analytics" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2aafa6e9-8d2b-4949-a325-4ca65ad27f74"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("51c68a85-6bba-4b21-87c5-33c1cea3dfe9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("909bd810-b80d-420e-9303-4d0a4e672a77"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dd82f9dc-73ac-4bb4-89bb-0a6ff59bc6fb"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f113e4dc-b21e-4828-996a-e521beb5f917"));
        }
    }
}
