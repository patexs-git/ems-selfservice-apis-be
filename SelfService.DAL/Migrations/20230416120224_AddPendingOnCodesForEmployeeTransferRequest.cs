using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingOnCodesForEmployeeTransferRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8a54485f-26bd-4fea-9249-bbabba73c53b"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير إدارة التعويضات", "Compensation Director" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("19497bb6-352f-49d3-9f25-5c5edcb6312a"), "فريق التعويضات", "Compensation Team", "CompensationTeam" },
                    { new Guid("8e492ca6-9616-4984-9746-1d526f3cfe8a"), "فريق التدوير", "Compensation Team", "MobilityTeam" },
                    { new Guid("42e4ebc5-d0cd-40ef-9875-6fc3375a69bb"), "مدير التدوير", "Mobility Director", "MobilityDirector" },
                    { new Guid("bbe56cdc-133f-4c64-8366-c0a4ce0ec6fc"), "مدير شركاء الاعمال", "HRBP Director", "HRBPDirector" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("19497bb6-352f-49d3-9f25-5c5edcb6312a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("42e4ebc5-d0cd-40ef-9875-6fc3375a69bb"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8e492ca6-9616-4984-9746-1d526f3cfe8a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bbe56cdc-133f-4c64-8366-c0a4ce0ec6fc"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8a54485f-26bd-4fea-9249-bbabba73c53b"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير الفوائد والتعويضات", "Benefits and Compensation Director" });
        }
    }
}
