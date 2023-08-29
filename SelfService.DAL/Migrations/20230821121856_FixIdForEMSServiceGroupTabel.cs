using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class FixIdForEMSServiceGroupTabel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("167b5a8d-2840-4b65-befb-83dc98ebdc28"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("2f3b371f-5370-4199-b262-b145591c7467"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("3c6f78c7-8c46-42bd-be53-1e7234b92c2b"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("4316bcdf-0053-451e-a5a9-3ab053a779c3"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("6f9b48fb-6083-4957-9bbb-78e9521cc677"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("779d6044-0f7b-4a04-95dd-c370dc79954a"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("910bf980-413f-4a80-b7fb-6c5326167bad"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("9969489e-7f66-4112-a858-da1c2167194b"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("9e5c6108-5a4c-49d7-83ca-4cdc8f9dcf3c"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("b2312160-b52d-4963-8d8e-9d016fd7ff3c"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("b573c1de-4f94-40e1-96c8-305d7a4ee92d"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("c5b3bc8f-a6a5-4a28-a798-36335f0080d8"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("ce78d833-5ebd-400b-8eaf-3afca62a5d41"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("d12c8048-b25e-408c-a358-eea9885a3eff"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("f42f884c-e741-49b2-be63-82cc716ccfd0"));

            migrationBuilder.InsertData(
                table: "EMSServiceGroups",
                columns: new[] { "Id", "EMSGroupId", "EMSServiceId" },
                values: new object[,]
                {
                    { new Guid("76080136-de21-444a-8d41-5101f7288ce2"), new Guid("437f9059-d29f-4157-b79b-75a9c5896e3e"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("3840111d-aba3-4964-9f1d-fdac8440146f"), new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("8ceb1429-dbaa-4427-a0c8-60d550a7247d"), new Guid("fcaee50c-0540-48bc-9c47-853e3b846319"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("6901a8fe-25bb-4557-912b-edb35490e919"), new Guid("014340e7-2614-46b6-9797-0a8395dc01bd"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("00f5df76-7d34-4251-9eef-67f30ad60741"), new Guid("71ba92ef-9c64-447b-b2bb-e0d97b0b0715"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("92a564a6-d28c-42b0-b384-8129c1592ccb"), new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("773276b2-cfd8-46f0-a884-b82753f714f4"), new Guid("bb916ef8-799a-4314-ac4e-4bb0e39dd754"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("8d2f74f5-1068-478b-8d53-9f5344c2a486"), new Guid("66466cef-764b-4e52-916a-818fae15fe4b"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("7f7d81ce-c9fd-429e-ab9b-9b006542f871"), new Guid("882ea42e-1881-4b1d-b191-94124088eb11"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("634b4a07-951b-4b3a-bf26-00de74080c5e"), new Guid("6153118e-33f3-456a-8bdd-210d506c754d"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("cd5fb8fb-8821-441b-891a-2da5e8a1b953"), new Guid("d19920e5-871e-41cc-863d-6ade504ddf22"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("1165b944-76f8-4888-bfc7-313bb6bc2f2f"), new Guid("6eea2d4b-8bbd-6545-bdec-0410111e23db"), new Guid("5d3f284e-08b4-4162-9616-6354595b0026") },
                    { new Guid("d2544d83-cef5-48fd-9e6d-48a894af56ea"), new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"), new Guid("5d3f284e-08b4-4162-9616-6354595b0026") },
                    { new Guid("8f6f614c-8eff-4d23-95e5-05a02658ea9c"), new Guid("739b23c0-dae2-460f-b9aa-e927ef03b236"), new Guid("5d3f284e-08b4-4162-9616-6354595b0026") },
                    { new Guid("d0421c58-c030-42fc-af1c-b0ba4bd2213e"), new Guid("1ec58bfc-dd7f-47f8-baaa-b714a6e9fd76"), new Guid("5d3f284e-08b4-4162-9616-6354595b0026") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("00f5df76-7d34-4251-9eef-67f30ad60741"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("1165b944-76f8-4888-bfc7-313bb6bc2f2f"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("3840111d-aba3-4964-9f1d-fdac8440146f"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("634b4a07-951b-4b3a-bf26-00de74080c5e"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("6901a8fe-25bb-4557-912b-edb35490e919"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("76080136-de21-444a-8d41-5101f7288ce2"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("773276b2-cfd8-46f0-a884-b82753f714f4"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("7f7d81ce-c9fd-429e-ab9b-9b006542f871"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("8ceb1429-dbaa-4427-a0c8-60d550a7247d"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("8d2f74f5-1068-478b-8d53-9f5344c2a486"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("8f6f614c-8eff-4d23-95e5-05a02658ea9c"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("92a564a6-d28c-42b0-b384-8129c1592ccb"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("cd5fb8fb-8821-441b-891a-2da5e8a1b953"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("d0421c58-c030-42fc-af1c-b0ba4bd2213e"));

            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("d2544d83-cef5-48fd-9e6d-48a894af56ea"));

            migrationBuilder.InsertData(
                table: "EMSServiceGroups",
                columns: new[] { "Id", "EMSGroupId", "EMSServiceId" },
                values: new object[,]
                {
                    { new Guid("9e5c6108-5a4c-49d7-83ca-4cdc8f9dcf3c"), new Guid("437f9059-d29f-4157-b79b-75a9c5896e3e"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("f42f884c-e741-49b2-be63-82cc716ccfd0"), new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("2f3b371f-5370-4199-b262-b145591c7467"), new Guid("fcaee50c-0540-48bc-9c47-853e3b846319"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("167b5a8d-2840-4b65-befb-83dc98ebdc28"), new Guid("014340e7-2614-46b6-9797-0a8395dc01bd"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("6f9b48fb-6083-4957-9bbb-78e9521cc677"), new Guid("71ba92ef-9c64-447b-b2bb-e0d97b0b0715"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("ce78d833-5ebd-400b-8eaf-3afca62a5d41"), new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("b573c1de-4f94-40e1-96c8-305d7a4ee92d"), new Guid("bb916ef8-799a-4314-ac4e-4bb0e39dd754"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("4316bcdf-0053-451e-a5a9-3ab053a779c3"), new Guid("66466cef-764b-4e52-916a-818fae15fe4b"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("d12c8048-b25e-408c-a358-eea9885a3eff"), new Guid("882ea42e-1881-4b1d-b191-94124088eb11"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("b2312160-b52d-4963-8d8e-9d016fd7ff3c"), new Guid("6153118e-33f3-456a-8bdd-210d506c754d"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("9969489e-7f66-4112-a858-da1c2167194b"), new Guid("d19920e5-871e-41cc-863d-6ade504ddf22"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") },
                    { new Guid("3c6f78c7-8c46-42bd-be53-1e7234b92c2b"), new Guid("6eea2d4b-8bbd-6545-bdec-0410111e23db"), new Guid("5d3f284e-08b4-4162-9616-6354595b0026") },
                    { new Guid("779d6044-0f7b-4a04-95dd-c370dc79954a"), new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"), new Guid("5d3f284e-08b4-4162-9616-6354595b0026") },
                    { new Guid("910bf980-413f-4a80-b7fb-6c5326167bad"), new Guid("739b23c0-dae2-460f-b9aa-e927ef03b236"), new Guid("5d3f284e-08b4-4162-9616-6354595b0026") },
                    { new Guid("c5b3bc8f-a6a5-4a28-a798-36335f0080d8"), new Guid("1ec58bfc-dd7f-47f8-baaa-b714a6e9fd76"), new Guid("5d3f284e-08b4-4162-9616-6354595b0026") }
                });
        }
    }
}
