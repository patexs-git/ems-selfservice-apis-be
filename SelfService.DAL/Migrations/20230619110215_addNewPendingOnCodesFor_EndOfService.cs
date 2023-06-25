using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addNewPendingOnCodesFor_EndOfService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("f5e0eabf-145b-4818-9004-9a1c3591bfe9"), "المدير المباشر", "DirectManager", "DirectManager" },
                    { new Guid("6c592b9a-1d9b-4840-952f-5f7810144c55"), "المدير العام لشريك الأعمال لرأس المال البشري", "HR Business Partner General Manager", "HRBusinessPartnerGM" },
                    { new Guid("f030864a-3a04-4109-860e-9ffd17428d9b"), "شريك الأعمال لرأس المال البشري", "Assigned HR Business Partner", "AssignedHRBusinessPartner" },
                    { new Guid("cb914a30-da1a-44b7-b08e-2a62a38b6d17"), "مدير المدير المباشر", "Manager Of Direct Manager", "ManagerOfDirectManager" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6c592b9a-1d9b-4840-952f-5f7810144c55"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cb914a30-da1a-44b7-b08e-2a62a38b6d17"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f030864a-3a04-4109-860e-9ffd17428d9b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f5e0eabf-145b-4818-9004-9a1c3591bfe9"));
        }
    }
}
