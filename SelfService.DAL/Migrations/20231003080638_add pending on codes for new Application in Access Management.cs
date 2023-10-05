using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingoncodesfornewApplicationinAccessManagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("1e7fa7e0-ac84-42c6-a03a-0866ba2681b5"), "المالك التقنى للتطبيق", "IT Application Owner", "GREETERITApplicationOwner" },
                    { new Guid("a1372955-f836-4946-a784-542ddde8b9ed"), "المالك التقنى للتطبيق", "IT Application Owner", "MOJITApplicationOwner" },
                    { new Guid("9a41c71f-79a4-4010-a985-a7786f70b499"), "المالك التقنى للتطبيق", "IT Application Owner", "LIJANITApplicationOwner" },
                    { new Guid("bf42ed0c-8f41-4d64-b7b6-e9ee342a7949"), "المالك التقنى للتطبيق", "IT Application Owner", "JIRAITApplicationOwner" },
                    { new Guid("d40ab1e4-e2f7-430b-8a72-a27f918ec550"), "المالك التقنى للتطبيق", "IT Application Owner", "CRMITApplicationOwner" },
                    { new Guid("c18f713e-7ce1-416b-a15f-da6653a87e08"), "المالك التقنى للتطبيق", "IT Application Owner", "REMEDYITApplicationOwner" },
                    { new Guid("3e6a05e2-bddc-4f10-a23b-ed7206021810"), "المالك التقنى للتطبيق", "IT Application Owner", "DIDITApplicationOwner" },
                    { new Guid("b7bef024-d307-40d9-a41a-da5776b279f9"), "المالك التقنى للتطبيق", "IT Application Owner", "ZAKATYITApplicationOwner" },
                    { new Guid("b1190d51-9171-4416-a948-671ccb3e6990"), "المالك التقنى للتطبيق", "IT Application Owner", "MURASALATITApplicationOwner" },
                    { new Guid("d3014070-2e48-4b78-a244-8dffd8b25648"), "المالك التقنى للتطبيق", "IT Application Owner", "EINVOICEITApplicationOwner" },
                    { new Guid("41fa2347-22c1-408b-b0fc-ae80e56f1d9d"), "المالك التقنى للتطبيق", "IT Application Owner", "ERADITApplicationOwner" },
                    { new Guid("a54b03ca-ed94-40ea-a846-3550729b2f08"), "المالك التقنى للتطبيق", "IT Application Owner", "NEBRASITApplicationOwner" },
                    { new Guid("48418bdd-3491-4010-a85c-de3dfba89aae"), "المالك التقنى للتطبيق", "IT Application Owner", "GSTCITApplicationOwner" },
                    { new Guid("4ffe1f80-f6c4-49dd-ae03-71dd98b0a358"), "المالك التقنى للتطبيق", "IT Application Owner", "BPMITApplicationOwner" },
                    { new Guid("84251017-4e44-4534-9308-d44351747b5c"), "المالك التقنى للتطبيق", "IT Application Owner", "SMSITApplicationOwner" },
                    { new Guid("a98375c4-0dca-47b4-8ab0-237bd19e2cbf"), "المالك التقنى للتطبيق", "IT Application Owner", "DPPITApplicationOwner" },
                    { new Guid("1e0cff1a-b9c8-476b-bb5a-1475b3fdcfe7"), "المالك التقنى للتطبيق", "IT Application Owner", "SAHLITApplicationOwner" },
                    { new Guid("478db17d-f69c-4ca4-a005-927fac610697"), "المالك التقنى للتطبيق", "IT Application Owner", "SASSMARTCONTRACTITApplicationOwner" },
                    { new Guid("910112e7-bfbb-48ba-9e36-ff04b1bf5843"), "المالك التقنى للتطبيق", "IT Application Owner", "LIVECHATITApplicationOwner" },
                    { new Guid("0c4b83d7-861b-4a1b-b514-e5e1a2195742"), "المالك التقنى للتطبيق", "IT Application Owner", "RETTITApplicationOwner" },
                    { new Guid("604df127-d6e4-4620-95b6-8992b27acb72"), "المالك التقنى للتطبيق", "IT Application Owner", "SAMAINQUIRYITApplicationOwner" },
                    { new Guid("b2b3fb28-4140-48cf-aac1-313d9804a0cc"), "المالك التقنى للتطبيق", "IT Application Owner", "MLSDITApplicationOwner" },
                    { new Guid("ab073ad7-e873-41cd-97a2-697a1a23d1bf"), "المالك التقنى للتطبيق", "IT Application Owner", "INQUIRYPORTALITApplicationOwner" },
                    { new Guid("9f26838d-c8e5-4334-aa8e-92df5af35a68"), "المالك التقنى للتطبيق", "IT Application Owner", "FATCAITApplicationOwner" },
                    { new Guid("48675ee6-5448-4dd6-9385-0c3518fbcdb0"), "المالك التقنى للتطبيق", "IT Application Owner", "CHATBOTITApplicationOwner" },
                    { new Guid("5bcd10bc-00ae-4a55-a10d-4b41528515d7"), "المالك التقنى للتطبيق", "IT Application Owner", "OPENTEXTITApplicationOwner" },
                    { new Guid("b6a5db00-40be-4b50-b2b9-674f707e3ecf"), "المالك التقنى للتطبيق", "IT Application Owner", "SAPERPITApplicationOwner" },
                    { new Guid("782d77c8-e23d-4981-bd20-1c8968541af9"), "المالك التقنى للتطبيق", "IT Application Owner", "DIWANITApplicationOwner" },
                    { new Guid("92e50825-0177-4314-b791-c5a5a26d1eda"), "المالك التقنى للتطبيق", "IT Application Owner", "PEGAITApplicationOwner" },
                    { new Guid("3e338049-4c48-4b42-b810-670693253273"), "المالك التقنى للتطبيق", "IT Application Owner", "SAMASERVICESITApplicationOwner" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0c4b83d7-861b-4a1b-b514-e5e1a2195742"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1e0cff1a-b9c8-476b-bb5a-1475b3fdcfe7"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1e7fa7e0-ac84-42c6-a03a-0866ba2681b5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3e338049-4c48-4b42-b810-670693253273"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3e6a05e2-bddc-4f10-a23b-ed7206021810"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("41fa2347-22c1-408b-b0fc-ae80e56f1d9d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("478db17d-f69c-4ca4-a005-927fac610697"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48418bdd-3491-4010-a85c-de3dfba89aae"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48675ee6-5448-4dd6-9385-0c3518fbcdb0"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4ffe1f80-f6c4-49dd-ae03-71dd98b0a358"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5bcd10bc-00ae-4a55-a10d-4b41528515d7"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("604df127-d6e4-4620-95b6-8992b27acb72"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("782d77c8-e23d-4981-bd20-1c8968541af9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("84251017-4e44-4534-9308-d44351747b5c"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("910112e7-bfbb-48ba-9e36-ff04b1bf5843"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("92e50825-0177-4314-b791-c5a5a26d1eda"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9a41c71f-79a4-4010-a985-a7786f70b499"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9f26838d-c8e5-4334-aa8e-92df5af35a68"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a1372955-f836-4946-a784-542ddde8b9ed"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a54b03ca-ed94-40ea-a846-3550729b2f08"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a98375c4-0dca-47b4-8ab0-237bd19e2cbf"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ab073ad7-e873-41cd-97a2-697a1a23d1bf"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b1190d51-9171-4416-a948-671ccb3e6990"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b2b3fb28-4140-48cf-aac1-313d9804a0cc"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b6a5db00-40be-4b50-b2b9-674f707e3ecf"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b7bef024-d307-40d9-a41a-da5776b279f9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bf42ed0c-8f41-4d64-b7b6-e9ee342a7949"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c18f713e-7ce1-416b-a15f-da6653a87e08"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d3014070-2e48-4b78-a244-8dffd8b25648"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d40ab1e4-e2f7-430b-8a72-a27f918ec550"));
        }
    }
}
