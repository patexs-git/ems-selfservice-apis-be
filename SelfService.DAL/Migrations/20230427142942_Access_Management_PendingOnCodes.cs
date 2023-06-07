using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Access_Management_PendingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("69a5f800-86a7-405c-b17a-fa2703c9b2a2"), "فريق تنفيذ الدردشة الحية", "LIVE CHAT Execution Team", "LIVECHATExecutionTeam" },
                    { new Guid("72dee67b-966e-491d-a72b-bc4f59c0b397"), "SAHL Execution Team", "SAHL Execution Team", "SAHLExecutionTeam" },
                    { new Guid("c4d2972a-71fa-4e80-ace3-d2458eb1430e"), "SAHEL Execution Team", "SAHEL Execution Team", "SAHELExecutionTeam" },
                    { new Guid("c151e3ed-de47-4ad2-837d-5e02615aea8d"), "REMEDY ITSML EXECITION TEAM", "REMEDY ITSM EXECITION TEAM", "REMEDYITSMExecutionTeam" },
                    { new Guid("e1e574f2-d887-4aca-b4ea-f45504b091ce"), "FAHES Execution Team", "FAHES Execution Team", "FAHESExecutionTeam" },
                    { new Guid("184eb42a-80b9-41b1-9e0c-76b93fff5a03"), "ERADECC Execution Team", "ERADECC Execution Team", "ERADECCExecutionTeam" },
                    { new Guid("1d689ca6-ff78-4855-8081-82cf4ae3efc8"), "BEGA EXECITION TEAM", "BEGA EXECITION TEAM", "BEGAExecutionTeam" },
                    { new Guid("a83e1751-ac29-461e-a773-371527c96d4d"), "MICROSOSFT TEAMS Execution Team", "MICROSOSFT TEAMS Execution Team", "MICROSOSFTTEAMSExecutionTeam" },
                    { new Guid("94fe0e23-8d03-4d62-a66f-a8598497dc6d"), "SPLUNK Execution Team", "SPLUNK Execution Team", "SPLUNKExecutionTeam" },
                    { new Guid("5a3c05f6-711f-4e01-b4b0-ed52d42190b5"), "CRM PORTAL EXECITION TEAM", "CRM PORTAL EXECITION TEAM", "CRMExecutionTeam" },
                    { new Guid("171fb82f-81c6-499f-aa73-e1d6fa750224"), "WEBEX PORTAL EXECITION TEAM", "WEBEX EXECITION TEAM", "WEBEXExecutionTeam" },
                    { new Guid("8fef18fa-1683-4948-b3c1-6d4fc1e4b64d"), "SMS Execution Team", "SMS Execution Team", "SMSExecutionTeam" },
                    { new Guid("5ce96753-29a2-4f57-9d9c-e65549884c08"), "FATCA PORTAL EXECITION TEAM", "FATCA PORTAL EXECITION TEAM", "FATCAExecutionTeam" },
                    { new Guid("367c2028-991a-423b-aa06-3f50b1a85df2"), "VOC Execution Team", "VOC Execution Team", "VOCExecutionTeam" },
                    { new Guid("720ba1dc-597b-4cfd-b9bf-896ec38c631a"), "CHATBOT Execution Team", "CHATBOT Execution Team", "CHATBOTExecutionTeam" },
                    { new Guid("e5f39262-3f5e-4419-9333-dd67924b1974"), "GSTC Execution Team", "GSTC Execution Team", "GSTCExecutionTeam" },
                    { new Guid("4531d783-7462-4933-9f37-5593649b160b"), "GREETER Execution Team", "GREETER Execution Team", "GREETERExecutionTeam" },
                    { new Guid("98be0631-a7f5-4950-aea7-71de45a0824e"), "استفسار فريق التنفيذ في البوابة", "INQUIRY PORTAL EXECITION TEAM", "INQUIRYPORTALEXECITIONTEAM" },
                    { new Guid("fe806b73-3dbe-4b28-bfe6-31ff22b89993"), "فريق الزكاة التنفيذي", "ZAKATY Execution Team", "ZAKATYExecutionTeam" },
                    { new Guid("5207c5b4-e569-49a5-b33f-9e3b652b5aa6"), "فريق تنفيذ المرسلات", "MURASALAT Execution Team", "MURASALATExecutionTeam" },
                    { new Guid("d750dcd9-cdba-4b7e-8ea7-d89cb53d9897"), "SMS Execution Team", "SMS Execution Team", "SAPERPExecutionTeam" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("171fb82f-81c6-499f-aa73-e1d6fa750224"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("184eb42a-80b9-41b1-9e0c-76b93fff5a03"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1d689ca6-ff78-4855-8081-82cf4ae3efc8"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("367c2028-991a-423b-aa06-3f50b1a85df2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4531d783-7462-4933-9f37-5593649b160b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5207c5b4-e569-49a5-b33f-9e3b652b5aa6"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5a3c05f6-711f-4e01-b4b0-ed52d42190b5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5ce96753-29a2-4f57-9d9c-e65549884c08"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("69a5f800-86a7-405c-b17a-fa2703c9b2a2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("720ba1dc-597b-4cfd-b9bf-896ec38c631a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("72dee67b-966e-491d-a72b-bc4f59c0b397"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8fef18fa-1683-4948-b3c1-6d4fc1e4b64d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("94fe0e23-8d03-4d62-a66f-a8598497dc6d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("98be0631-a7f5-4950-aea7-71de45a0824e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a83e1751-ac29-461e-a773-371527c96d4d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c151e3ed-de47-4ad2-837d-5e02615aea8d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c4d2972a-71fa-4e80-ace3-d2458eb1430e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d750dcd9-cdba-4b7e-8ea7-d89cb53d9897"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e1e574f2-d887-4aca-b4ea-f45504b091ce"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e5f39262-3f5e-4419-9333-dd67924b1974"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("fe806b73-3dbe-4b28-bfe6-31ff22b89993"));
        }
    }
}
