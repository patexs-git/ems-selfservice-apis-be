using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingOnCodeforCreateCancel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("53ea6429-aa1a-4564-b4de-bdbda583d610"),
                column: "PendingOnCode",
                value: "SectionHeadOfReports");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ed3cef99-da30-49d5-9320-49400cb5e335"),
                column: "PendingOnCode",
                value: "InspectionAndControlOfficers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("53ea6429-aa1a-4564-b4de-bdbda583d610"),
                column: "PendingOnCode",
                value: "DirectorOfCommunicationsDepartment");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ed3cef99-da30-49d5-9320-49400cb5e335"),
                column: "PendingOnCode",
                value: "ReportInvestigators");
        }
    }
}
