using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addcustompendingoncodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("0f889988-badf-4822-8957-c94496b902c8"), "فريق التأمين الطبي", "Medical Insurance Team", "MedicalInsurance" },
                    { new Guid("5063da8a-2119-4c87-b160-269c891cac74"), "مدير قسم المركبات", "Vehicle Department Manager", "VehicleTeamManager" },
                    { new Guid("3496dd4f-92ab-4899-bedc-51cb23974bcc"), "قسم المركبات", "Vehicle Department", "VehicleTeam" },
                    { new Guid("a08939ff-fbdc-4176-8fd2-ac10e91e642a"), "مدير قسم الاستقبال و الفسح", "Declaration And Clearance Department Manager", "DeclarationAndClearanceTeamManager" },
                    { new Guid("0fb94c1c-d453-496f-bf33-1b8a6b5004fe"), "قسم الاستقبال و الفسح", "Declaration And Clearance Department", "DeclarationAndClearanceTeam" },
                    { new Guid("f2de0612-d576-48be-8e48-5cbe4b77ad18"), "مدير قسم عمليات المعاينة بعد الفسح", "Inspection Customs Clearance Department Manager", "InspectionCustomsClearanceTeamManager" },
                    { new Guid("fcee5073-9544-4f58-8708-e7b43d7fb319"), "قسم عمليات المعاينة بعد الفسح", "Inspection Customs Clearance Department", "InspectionCustomsClearanceTeam" },
                    { new Guid("f695def7-2256-4612-b9fe-a32eee00cec2"), "مدير قسم عمليات المعاينة/الجوى", "Airports Inspection Department Manager", "AirportsInspectionTeamManager" },
                    { new Guid("6e8033b2-94cf-4583-ab95-c1eaa06b5984"), "قسم عمليات المعاينة/الجوى", "Airports Inspection Department", "AirportsInspectionTeam" },
                    { new Guid("00118d26-9e10-4736-ad1d-e3f0e8e5ddf2"), "مدير قسم عمليات المعاينة/البحرى", "SeePorts Inspection Department Manager", "SeePortsInspectionTeamManager" },
                    { new Guid("017d1256-b199-405c-89a9-6af5e9031473"), "قسم عمليات المعاينة/البحرى", "SeePorts Inspection Department", "SeePortsInspectionTeam" },
                    { new Guid("14fdbf58-2be2-471f-99d9-6f20068669fb"), "مدير قسم عمليات المعاينة/البرى", "Inspection Department Manager", "InspectionTeamManager" },
                    { new Guid("b7ddbdad-edfb-4212-98fe-789e67ae1999"), "قسم الإدخال المؤقت", "Temporary Entry Department", "TemporaryEntryTeam" },
                    { new Guid("f6ac0d45-9fec-4eba-aaf8-d4423bc6396e"), "قسم عمليات المعاينة/البرى", "Inspection Department", "InspectionTeam" },
                    { new Guid("7c1fbf12-5040-4776-b613-0e9e7cf7701c"), "قسم عمليات المشغلين", "Operators Department", "OperatorsTeam" },
                    { new Guid("7d9b0cae-cf43-47e4-8bf9-4c575e2fa0a6"), "مدير قسم الغش التجارى", "Commercial Fraud Department Manager", "CommercialFraudTeamManager" },
                    { new Guid("ad69b206-4589-4582-832f-46cf16a2594c"), "قسم الغش التجارى", "Commercial Fraud Department", "CommercialFraudTeam" },
                    { new Guid("0a58ab52-2953-4aaa-ac72-b88c27c6d986"), "مدير قسم التعهدات", "Pledges Department Manager", "PledgesTeamManager" },
                    { new Guid("a7510f14-2dec-40ba-a766-2f90644cd5fa"), "قسم التعهدات", "Pledges Department", "PledgesTeam" },
                    { new Guid("935f0bfc-f5a2-4178-b474-6a0a31c3747f"), "مدير قسم التعريفة و القيود", "Tariffs And Restrictions Department Manager", "TariffsAndRestrictionsTeamManager" },
                    { new Guid("7c564351-92a2-4daf-b838-0777c0a5be3d"), "قسم التعريفة و القيود", "Tariffs And Restrictions Department", "TariffsAndRestrictionsTeam" },
                    { new Guid("def98904-4d1a-4b5f-923f-3d3137ac9a04"), "مدير قسم الإعفاءات و التأمين", "Exemptions Department Manager", "ExemptionsTeamManager" },
                    { new Guid("c2541d69-6e80-415c-8c8b-d7b8fbce4e13"), "قسم الإعفاءات و التأمين", "Exemptions Department", "ExemptionsTeam" },
                    { new Guid("566cbb2e-f0a7-48ee-aafa-88f5357df597"), "مدير قسم القيمه", "Valuation Department Manager", "ValuationTeamManager" },
                    { new Guid("0f367bcd-7568-4efb-9c3e-65589a6c8c98"), "قسم القيمه", "Valuation Department", "ValuationTeam" },
                    { new Guid("9568fe59-9bb9-4911-bba2-1b6a39794995"), "مدير قسم عمليات المشغلين", "Operators Department Manager", "OperatorsTeamManager" },
                    { new Guid("4958eabf-c7f9-46fb-bef7-cb2fa234283c"), "مدير قسم الإدخال المؤقت", "Vehicle Department Manager", "TemporaryEntryTeamManager" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("00118d26-9e10-4736-ad1d-e3f0e8e5ddf2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("017d1256-b199-405c-89a9-6af5e9031473"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0a58ab52-2953-4aaa-ac72-b88c27c6d986"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0f367bcd-7568-4efb-9c3e-65589a6c8c98"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0f889988-badf-4822-8957-c94496b902c8"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0fb94c1c-d453-496f-bf33-1b8a6b5004fe"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("14fdbf58-2be2-471f-99d9-6f20068669fb"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3496dd4f-92ab-4899-bedc-51cb23974bcc"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4958eabf-c7f9-46fb-bef7-cb2fa234283c"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5063da8a-2119-4c87-b160-269c891cac74"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("566cbb2e-f0a7-48ee-aafa-88f5357df597"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6e8033b2-94cf-4583-ab95-c1eaa06b5984"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7c1fbf12-5040-4776-b613-0e9e7cf7701c"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7c564351-92a2-4daf-b838-0777c0a5be3d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7d9b0cae-cf43-47e4-8bf9-4c575e2fa0a6"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("935f0bfc-f5a2-4178-b474-6a0a31c3747f"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9568fe59-9bb9-4911-bba2-1b6a39794995"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a08939ff-fbdc-4176-8fd2-ac10e91e642a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a7510f14-2dec-40ba-a766-2f90644cd5fa"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ad69b206-4589-4582-832f-46cf16a2594c"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b7ddbdad-edfb-4212-98fe-789e67ae1999"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c2541d69-6e80-415c-8c8b-d7b8fbce4e13"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("def98904-4d1a-4b5f-923f-3d3137ac9a04"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f2de0612-d576-48be-8e48-5cbe4b77ad18"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f695def7-2256-4612-b9fe-a32eee00cec2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f6ac0d45-9fec-4eba-aaf8-d4423bc6396e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("fcee5073-9544-4f58-8708-e7b43d7fb319"));
        }
    }
}
