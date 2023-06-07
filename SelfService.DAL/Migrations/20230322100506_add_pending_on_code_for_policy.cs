using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class add_pending_on_code_for_policy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e297e26f-acc4-4d62-8a69-4393f96d513f"),
                column: "NameAr",
                value: "نائب المحافظ لرأس المال البشري");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("3a94d9ab-d706-462d-8eb1-a29b96e2d5ca"), "الشؤون القانونية", "Vice Governor for Legal Affairs", "ViceGovernorforLegalAffairsHRPolicy" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("3982b2a3-72ef-4710-8423-515ffcb67b96"), "إدارة المكافآت الشاملة و السياسات", "Total rewards and talent management section manager", "TotalRewardsAndTalentManagementSectionManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3982b2a3-72ef-4710-8423-515ffcb67b96"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3a94d9ab-d706-462d-8eb1-a29b96e2d5ca"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e297e26f-acc4-4d62-8a69-4393f96d513f"),
                column: "NameAr",
                value: "وكيل المحافظ لرأس المال البشري");
        }
    }
}
