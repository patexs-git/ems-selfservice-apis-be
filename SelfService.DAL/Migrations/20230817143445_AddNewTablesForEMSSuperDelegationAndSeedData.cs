using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewTablesForEMSSuperDelegationAndSeedData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMSGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Code = table.Column<string>(maxLength: 255, nullable: false),
                    NameEn = table.Column<string>(maxLength: 255, nullable: false),
                    NameAr = table.Column<string>(maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EMSServices",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    NameEn = table.Column<string>(maxLength: 255, nullable: false),
                    NameAr = table.Column<string>(maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSServices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EMSServiceGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EMSServiceId = table.Column<Guid>(nullable: false),
                    EMSGroupId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSServiceGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSServiceGroups_EMSGroups_EMSGroupId",
                        column: x => x.EMSGroupId,
                        principalTable: "EMSGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EMSServiceGroups_EMSServices_EMSServiceId",
                        column: x => x.EMSServiceId,
                        principalTable: "EMSServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "EMSGroups",
                columns: new[] { "Id", "Code", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { new Guid("437f9059-d29f-4157-b79b-75a9c5896e3e"), "EMSHRBusinessPartner", "شريك الأعمال لرأس المال البشري", "HR Business Partner" },
                    { new Guid("6eea2d4b-8bbd-6545-bdec-0410111e23db"), "DM", "المدير المباشر", "Direct Manager" },
                    { new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"), "Recruiter", "اخصائي التوظيف", "Recruiter" },
                    { new Guid("739b23c0-dae2-460f-b9aa-e927ef03b236"), "ZATCAAcademy", "أكاديمية الزكاة", "Zatca Academy" },
                    { new Guid("1ec58bfc-dd7f-47f8-baaa-b714a6e9fd76"), "InterviewPanel", "لجنة التقييم", "Evaluation Committee" },
                    { new Guid("fcaee50c-0540-48bc-9c47-853e3b846319"), "HiringManager", "مدير التوظيف", "Hiring Manager" },
                    { new Guid("014340e7-2614-46b6-9797-0a8395dc01bd"), "GMOfHiringManager", "المدير العام للقطاع", "GM of Business Unit" },
                    { new Guid("71ba92ef-9c64-447b-b2bb-e0d97b0b0715"), "DeputyGovernorOfHiringManager", "نائب المحافظ عن القطاع", "Deputy Governor of Business Unit" },
                    { new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"), "SecurityUnit", "وحدة التحري الأمني", "Security Unit" },
                    { new Guid("bb916ef8-799a-4314-ac4e-4bb0e39dd754"), "EMSCompensation", "فريق التعويضات", "Compensation Team" },
                    { new Guid("66466cef-764b-4e52-916a-818fae15fe4b"), "EMSCompensationTeamManager", "مدير التعويضات", "Compensation Manager" },
                    { new Guid("882ea42e-1881-4b1d-b191-94124088eb11"), "EMSGMTalentManagementAndPerformance", "المدير العام للمواهب والأداء", "GM of Talent & Performance" },
                    { new Guid("6153118e-33f3-456a-8bdd-210d506c754d"), "EMSDeputyGovernorHR", "نائب المحافظ", "Deputy Governor HR" },
                    { new Guid("d19920e5-871e-41cc-863d-6ade504ddf22"), "GOVERNOR", "المحافظ", "Governor" }
                });

            migrationBuilder.InsertData(
                table: "EMSServices",
                columns: new[] { "Id", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { new Guid("43bc92f9-613e-44fb-adea-d517a4f85049"), "طلب وظيفة داخلية", "Internal Job Request" },
                    { new Guid("5d3f284e-08b4-4162-9616-6354595b0026"), "التقدم لوظيفة داخلية", "Apply for Internal Job" }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_EMSServiceGroups_EMSGroupId",
                table: "EMSServiceGroups",
                column: "EMSGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_EMSServiceGroups_EMSServiceId",
                table: "EMSServiceGroups",
                column: "EMSServiceId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSServiceGroups");

            migrationBuilder.DropTable(
                name: "EMSGroups");

            migrationBuilder.DropTable(
                name: "EMSServices");
        }
    }
}
