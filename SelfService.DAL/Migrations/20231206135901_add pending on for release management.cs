using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingonforreleasemanagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5daef414-f55a-4bdd-a776-78659900fd9d"),
                column: "NameAr",
                value: "مدير المجلس الاستشاري للتغيير");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("109e55c0-7944-49a8-bdac-459d34970c34"), "عضو المجلس الاستشاري", "CAB Member", "CABMember" },
                    { new Guid("238df7be-5500-4df1-851d-dbf715b07417"), "مالك الإجراء", "Business Owner", "BusinessOwnerCAB" },
                    { new Guid("0c98bc3c-56b2-42ed-aa98-664c052362b2"), "وكيل المحافظ", "Deputy Governor", "DeputyGovernor" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0c98bc3c-56b2-42ed-aa98-664c052362b2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("109e55c0-7944-49a8-bdac-459d34970c34"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("238df7be-5500-4df1-851d-dbf715b07417"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5daef414-f55a-4bdd-a776-78659900fd9d"),
                column: "NameAr",
                value: "CAB Chairman");
        }
    }
}
