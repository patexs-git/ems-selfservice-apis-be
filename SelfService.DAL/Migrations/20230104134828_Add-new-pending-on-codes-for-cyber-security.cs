using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Addnewpendingoncodesforcybersecurity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("475ba07f-fdfc-48e0-9c7c-2ead74da52a1"), "مدير استخبارات التهديد", "Threat Intelligence Manager", "ThreatIntelligenceManager" },
                    { new Guid("29542ccd-7c83-4a56-869f-301d504aa2ae"), "الفريق المسؤول", "Responsible Team", "SystemTeam" },
                    { new Guid("a46935dc-4cee-42a1-97ba-4797c534b335"), "الفريق المسؤول", "Responsible Team", "HelpDeskTeam" },
                    { new Guid("3e411dbe-0d90-498d-b51b-28b1e0cf69f2"), "الفريق المسؤول", "Responsible Team", "SecurityOperationsTeam" },
                    { new Guid("a0777eef-5024-4e74-834b-077c79a343c0"), "الفريق المسؤول", "Responsible Team", "NetworkTeam" },
                    { new Guid("2b80ae8e-4663-4d69-bf75-33677157a203"), "الفريق المسؤول", "Responsible Team", "IAMTeam" },
                    { new Guid("f4343965-3fa1-486f-bb43-123dcbd218e4"), "مدير الفريق المسؤول", "Responsible Team Manager", "SystemTeamManager" },
                    { new Guid("192ebf8c-31ad-446d-ae3c-c90e031c49f8"), "مدير الفريق المسؤول", "Responsible Team Manager", "HelpDeskTeamManager" },
                    { new Guid("3830bd46-5ecd-4c62-a68e-b3f4990d7ebd"), "مدير الفريق المسؤول", "Responsible Team Manager", "SecurityOperationsTeamManager" },
                    { new Guid("fcebd1d9-6bd5-4b17-926b-4409bea43579"), "مدير الفريق المسؤول", "Responsible Team Manager", "NetworkTeamManager" },
                    { new Guid("cb2df5ce-8ae4-41ce-a6c5-fa5cbe16516e"), "مدير الفريق المسؤول", "Responsible Team Manager", "IAMTeamManager" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("192ebf8c-31ad-446d-ae3c-c90e031c49f8"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("29542ccd-7c83-4a56-869f-301d504aa2ae"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2b80ae8e-4663-4d69-bf75-33677157a203"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3830bd46-5ecd-4c62-a68e-b3f4990d7ebd"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3e411dbe-0d90-498d-b51b-28b1e0cf69f2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("475ba07f-fdfc-48e0-9c7c-2ead74da52a1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a0777eef-5024-4e74-834b-077c79a343c0"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a46935dc-4cee-42a1-97ba-4797c534b335"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cb2df5ce-8ae4-41ce-a6c5-fa5cbe16516e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f4343965-3fa1-486f-bb43-123dcbd218e4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("fcebd1d9-6bd5-4b17-926b-4409bea43579"));
        }
    }
}
