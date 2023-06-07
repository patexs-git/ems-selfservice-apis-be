using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewRequestsPendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("d1d24e4d-0f59-4f51-bea8-7212697e92c3"), "محلل برامج راس المال البشري", "HC Program Analyst", "HCAnalyst" },
                    { new Guid("aff3670d-bc18-4378-80c3-bce16e8eb492"), "اخصائي برامج راس المال البشري", "HC Program Specialist", "HCSpecailist" },
                    { new Guid("ae059932-ad54-48a4-a83a-26aceaed8206"), "رئيس قسم برامج راس المال البشري", "HC Program Manager", "HCManager" }
                });

            migrationBuilder.InsertData(
                table: "RequestStatuses",
                columns: new[] { "Id", "NameAr", "NameEn", "ParentId", "StatusCode", "StatusColor" },
                values: new object[] { 14, "تم إعادته", "Sent Back", null, "SENT_BACK", "ORANGE" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ae059932-ad54-48a4-a83a-26aceaed8206"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("aff3670d-bc18-4378-80c3-bce16e8eb492"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1d24e4d-0f59-4f51-bea8-7212697e92c3"));

            migrationBuilder.DeleteData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 14);
        }
    }
}
