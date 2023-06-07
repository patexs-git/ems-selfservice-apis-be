using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AdminControl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConsoleGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Code = table.Column<string>(nullable: true),
                    NameEn = table.Column<string>(nullable: true),
                    NameAr = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsoleGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsoleServices",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    NameEn = table.Column<string>(nullable: true),
                    NameAr = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsoleServices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsoleRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Code = table.Column<string>(nullable: true),
                    NameEn = table.Column<string>(nullable: true),
                    NameAr = table.Column<string>(nullable: true),
                    ConsoleServiceId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsoleRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsoleRequests_ConsoleServices_ConsoleServiceId",
                        column: x => x.ConsoleServiceId,
                        principalTable: "ConsoleServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsoleServiceGroup",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ConsoleServiceId = table.Column<Guid>(nullable: false),
                    ConsoleGroupId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsoleServiceGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsoleServiceGroup_ConsoleGroups_ConsoleGroupId",
                        column: x => x.ConsoleGroupId,
                        principalTable: "ConsoleGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsoleServiceGroup_ConsoleServices_ConsoleServiceId",
                        column: x => x.ConsoleServiceId,
                        principalTable: "ConsoleServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsoleUserServices",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    ConsoleServiceGroupId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsoleUserServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsoleUserServices_ConsoleServiceGroup_ConsoleServiceGroupId",
                        column: x => x.ConsoleServiceGroupId,
                        principalTable: "ConsoleServiceGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ConsoleGroups",
                columns: new[] { "Id", "Code", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { new Guid("760314f6-1419-4704-921d-51077f6c571a"), "CPUOfficers", "وحدة المعالجة المركزية", "Central Processing Unit {CPU)" },
                    { new Guid("71170cba-9c3d-473f-867f-028c9778033e"), "CollectionOfficers", "التحصيل", "Collection" },
                    { new Guid("9a35c911-df1e-4eff-a430-aeb2f46ab8cb"), "EntriesOfficers", "القيود", "Entries" },
                    { new Guid("91af0cb5-6afa-463c-82b0-72d976f8feed"), "RegistrationOfficers", "التسجيل", "Registration" },
                    { new Guid("1f861966-7295-4a9f-9ae6-eb9b1aa61ece"), "CPUL2Officers", "وحدة المعالجة المركزية-2 (الدعم)", "Central Processing Unit Level-2 {CPU L2) Support" }
                });

            migrationBuilder.InsertData(
                table: "ConsoleServices",
                columns: new[] { "Id", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { new Guid("ea6304c2-d85b-4ff0-98fe-a8b98a95e5f3"), "تحديث البيانات", "Update Information" },
                    { new Guid("ea6304c2-d85b-4ff0-98fe-a7b98a95e5f3"), "الإقرارات", "Declarations" },
                    { new Guid("ea6343c2-d85b-4ff0-98fe-a7b98a95e5f3"), "التحصيل", "Collection" },
                    { new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b99e5f3"), "التسجيل", "Registration" },
                    { new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b88e5f3"), "القيود", "Entries" },
                    { new Guid("85dca562-98a8-405b-87ca-c68500dc6fc1"), "التقسيط", "Installment" },
                    { new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b95e5f3"), "اصدار شهادة", "Certificate Issuing" }
                });

            migrationBuilder.InsertData(
                table: "ConsoleRequests",
                columns: new[] { "Id", "Code", "ConsoleServiceId", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { new Guid("aa9c8515-ebd7-4bdb-80fc-7b64ffd2d477"), "IssuingCertificate", new Guid("ea6304c2-d85b-4ff0-98fe-a8b98a95e5f3"), "اصدار شهادة", "Issuing a certificate" },
                    { new Guid("3d02a9f6-94a5-41a1-a23e-5e68e0d938f5"), "EntriesInsertionAndCancelation", new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b88e5f3"), "إدراج وإلغاء القيود", "Entries insertion and cancelation" },
                    { new Guid("cc23cccb-ce16-498d-99c8-d5c011b761b7"), "MaintenanceTaxpayersAccounts", new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b88e5f3"), "صيانة حسابات المكلفين", "Maintenance taxpayers accounts" },
                    { new Guid("7b8aca32-3dd5-4383-996a-905207400f9d"), "TINRegistration", new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b99e5f3"), "تسجيل رقم مميز", "TIN Registration PDT" },
                    { new Guid("f05e5f07-39f8-454f-b9af-ccfb4473c53d"), "VATRegistration", new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b99e5f3"), "تسجيل ضريبة القيمة المضافة", "VAT Registration PDT" },
                    { new Guid("0e63b346-0f19-40e6-9bff-3abf5ac5ae19"), "ReactivateTIN", new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b99e5f3"), "إعادة تفعيل رقم مميز", "Reactivate TIN Registration PDT" },
                    { new Guid("fcf2a6ad-9d9c-4c85-a450-cc046389e6db"), "ReactivateExcise", new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b99e5f3"), "إعادة تفعيل التسجيل في الضريبة الانتقائية", "Reactive Excise Registration PDT" },
                    { new Guid("c9dccc8e-d07c-4b53-9080-2afd0b764831"), "ReactivateVAT", new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b99e5f3"), "إعادة تفعيل ضريبة القيمة المضافة", "Reactivate VAT Registration PDT" },
                    { new Guid("0fab2440-52d1-4bf3-853b-36d1cae4e385"), "TINVAT", new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b99e5f3"), "تسجيل رقم مميز وضريبة القيمة المضافة", "TIN & VAT registration PDT" },
                    { new Guid("202057a0-3997-4573-a875-ecad3a0f487a"), "ApprovedInstallmentPlanInsertion", new Guid("85dca562-98a8-405b-87ca-c68500dc6fc1"), "إدراج خطة تقسيط معتمدة", "Approved installment plan insertion" },
                    { new Guid("2b7c1605-2d5a-4d87-932d-c3c5ecebd668"), "CancellationInstallmentPlan", new Guid("ea6343c2-d85b-4ff0-98fe-a7b98a95e5f3"), "إلغاء خطة التقسيط لوجود حالة فحص للإقرار", "Cancellation of the installment plan due to the presence of an examination status for the declaration" },
                    { new Guid("beb63039-288c-43f1-97e7-084968a4785a"), "ExciseRPDT", new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b99e5f3"), "تسجيل في الضريبة الانتقائية", "Excise registration PDT" },
                    { new Guid("5091c7f4-cb7d-487a-aa53-4d49bcddebaa"), "DeleteAdeclaration", new Guid("ea6304c2-d85b-4ff0-98fe-a7b98a95e5f3"), "حذف إقرار", "Delete a declaration" },
                    { new Guid("dcd19710-bed4-41d3-98ea-e0a1beed5bab"), "DeclarationIssuingAmendment", new Guid("ea6304c2-d85b-4ff0-98fe-a7b98a95e5f3"), "إصدار أو تعديل إقرار", "Declaration Issuing/Amendment" },
                    { new Guid("c29b4e47-1bb9-4fd4-ab5f-3ac232e1d98d"), "TransferfetAccounts", new Guid("ea6304c2-d85b-4ff0-98fe-a7b98a95e5f3"), "التحويل من تقديري إلى حسابات", "Transfer from estimated to accounts" },
                    { new Guid("68a338c2-bdda-457d-90f6-097beb6a0203"), "TransferfqtminVAT", new Guid("ea6304c2-d85b-4ff0-98fe-a7b98a95e5f3"), "التحويل من ربعي إلى شهري في ضريبة القيمة المضافة", "Transfer from quarter to monthly in VAT" },
                    { new Guid("207d9992-c17a-4c32-9864-125b46270cf1"), "EffectiveDateModification", new Guid("ea6304c2-d85b-4ff0-98fe-a8b98a95e5f3"), "تعديل تاريخ النفاذ", "Effective date modification" },
                    { new Guid("ddfa7151-c2c9-4bab-a42f-7742da9e362e"), "ModifyTheStartingOfProportionsPartners", new Guid("ea6304c2-d85b-4ff0-98fe-a8b98a95e5f3"), "تعديل نسب الشركاء", "Modify the starting of proportions Partners" },
                    { new Guid("a82ab2f6-5ef0-45cb-a21b-a34187febaef"), "CapitalAmendment", new Guid("ea6304c2-d85b-4ff0-98fe-a8b98a95e5f3"), "تعديل رأس المال", "Capital amendment" },
                    { new Guid("f24f3396-ce40-46da-9a07-5a5cc0b07774"), "UpdateRegistrationInformation", new Guid("ea6304c2-d85b-4ff0-98fe-a8b98a95e5f3"), "تحديث بيانات التسجيل", "Update registration information" },
                    { new Guid("1bb4057d-cfdb-4d07-83be-cd9fdbcdfcc1"), "closecollection", new Guid("ea6343c2-d85b-4ff0-98fe-a7b98a95e5f3"), "طلب إقفال حالة تحصيل", "Close a collection case request" }
                });

            migrationBuilder.InsertData(
                table: "ConsoleServiceGroup",
                columns: new[] { "Id", "ConsoleGroupId", "ConsoleServiceId" },
                values: new object[,]
                {
                    { new Guid("2daaf349-cad1-4272-a6bb-88d6c196d3fb"), new Guid("71170cba-9c3d-473f-867f-028c9778033e"), new Guid("ea6343c2-d85b-4ff0-98fe-a7b98a95e5f3") },
                    { new Guid("a8618852-e442-473c-80e4-719b343513c4"), new Guid("760314f6-1419-4704-921d-51077f6c571a"), new Guid("ea6304c2-d85b-4ff0-98fe-a7b98a95e5f3") },
                    { new Guid("84c8e593-b23d-42b4-a5df-2f3bc85d76e5"), new Guid("91af0cb5-6afa-463c-82b0-72d976f8feed"), new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b99e5f3") },
                    { new Guid("97c655eb-545a-411c-8b9c-f1acfed224d8"), new Guid("760314f6-1419-4704-921d-51077f6c571a"), new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b99e5f3") },
                    { new Guid("e7ddadee-47ae-4ee0-8f80-5f7263b750cf"), new Guid("9a35c911-df1e-4eff-a430-aeb2f46ab8cb"), new Guid("ea6343c2-d85b-4ff0-98fe-a7a89b88e5f3") },
                    { new Guid("811116c0-0ca4-4d50-96ac-e10d2f27dfd9"), new Guid("9a35c911-df1e-4eff-a430-aeb2f46ab8cb"), new Guid("85dca562-98a8-405b-87ca-c68500dc6fc1") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConsoleRequests_ConsoleServiceId",
                table: "ConsoleRequests",
                column: "ConsoleServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsoleServiceGroup_ConsoleGroupId",
                table: "ConsoleServiceGroup",
                column: "ConsoleGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsoleServiceGroup_ConsoleServiceId",
                table: "ConsoleServiceGroup",
                column: "ConsoleServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsoleUserServices_ConsoleServiceGroupId",
                table: "ConsoleUserServices",
                column: "ConsoleServiceGroupId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConsoleRequests");

            migrationBuilder.DropTable(
                name: "ConsoleUserServices");

            migrationBuilder.DropTable(
                name: "ConsoleServiceGroup");

            migrationBuilder.DropTable(
                name: "ConsoleGroups");

            migrationBuilder.DropTable(
                name: "ConsoleServices");
        }
    }
}
