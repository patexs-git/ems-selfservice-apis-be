using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingOnPartnership : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("2253605f-29fe-4e2b-9a68-d6840044fc67"), "مدير عام الإدارة العامة للشركات الإستراتيجية", "Strategic Partnership General Manager", "StPartnershipGM" },
                    { new Guid("6ebd0078-e25a-4b36-84a1-7382786974f8"), "مدير إدارة الشركات الحكومية", "Strategic Partnership Government Director", "StPartnershipGovernmentDirector" },
                    { new Guid("306241d3-1f06-4fa7-bd01-689ac0f86b2e"), "مدير إدارة الشركات الخاصة", "Strategic Partnership Private Director", "StPartnershipPrivateDirector" },
                    { new Guid("b600cab2-114d-479e-96e4-65a48b0942ad"), "مديرالشركات الخاصة", "Strategic Partnership Private Manager", "StPartnershipPrivateManager" },
                    { new Guid("ee58dd27-d6b6-4690-bd53-a86d6dd22cd0"), "مديرالشركات الحكومية", "Strategic Partnership Government Manager", "StPartnershipGovernmentManager" },
                    { new Guid("90b1a3bb-a961-4d03-9fd5-942768716ea1"), "إدارة مراقبة الشركات وتطويرها", "Partnerships Monitoring and Improvement Department", "PartnershipsMonitoringAndImprovementDepartment" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2253605f-29fe-4e2b-9a68-d6840044fc67"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("306241d3-1f06-4fa7-bd01-689ac0f86b2e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6ebd0078-e25a-4b36-84a1-7382786974f8"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("90b1a3bb-a961-4d03-9fd5-942768716ea1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b600cab2-114d-479e-96e4-65a48b0942ad"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ee58dd27-d6b6-4690-bd53-a86d6dd22cd0"));
        }
    }
}
