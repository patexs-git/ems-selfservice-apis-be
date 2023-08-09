using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSTrasnferProcessMissingPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e87a4ef2-f141-4db9-925d-32d8f838a2df"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المدير الثاني1  (الحالي)", "Second Manager 1 (Current)" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("20fb31c9-8f90-4906-903c-54d4a5e9e516"), "المدير الثاني3 (الحالي)", "Second Manager 3 (Current)", "EMSSecondManagerN3" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("5c9439e3-0731-42c9-809d-9a06ab4a39c7"), "المدير الثاني2 (الحالي)", "Second Manager 2 (Current)", "EMSSecondManagerN2" });

            //migrationBuilder.AddForeignKey(
            //    name: "FK_EMSTempAssignmentRequestsDashboards_RequestStatuses_statusId",
            //    table: "EMSTempAssignmentRequestsDashboards",
            //    column: "statusId",
            //    principalTable: "RequestStatuses",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_EMSTransferProcesRequestsDashboards_RequestStatuses_StatusId",
            //    table: "EMSTransferProcesRequestsDashboards",
            //    column: "StatusId",
            //    principalTable: "RequestStatuses",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_EMSTempAssignmentRequestsDashboards_RequestStatuses_statusId",
            //    table: "EMSTempAssignmentRequestsDashboards");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_EMSTransferProcesRequestsDashboards_RequestStatuses_StatusId",
            //    table: "EMSTransferProcesRequestsDashboards");

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("20fb31c9-8f90-4906-903c-54d4a5e9e516"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5c9439e3-0731-42c9-809d-9a06ab4a39c7"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e87a4ef2-f141-4db9-925d-32d8f838a2df"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المدير الثاني (الحالي)", "Second Manager (Current)" });
        }
    }
}
