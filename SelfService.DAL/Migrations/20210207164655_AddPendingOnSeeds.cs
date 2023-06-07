using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingOnSeeds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("bd353ab2-6773-4c94-baa3-72e07ce17ee8"), "فريق الموارد البشرية", "HR Team", "HR_GOSI" },
                    { new Guid("5ca9b685-1c79-4b3d-a4c8-a51df1f5f8af"), "فريق الموارد البشرية", "HR Team", "HR_Followup" },
                    { new Guid("409a3ac5-8187-4f16-8bed-67f575bbf351"), "فريق الموارد البشرية", "HR Team", "HR_Medical" },
                    { new Guid("d1bfd01b-ec37-4548-9fab-6b7bb91f80e2"), "فريق الموارد البشرية", "HR Team", "HR_Salaries" },
                    { new Guid("23b1deec-a297-4a91-9b72-ebdcc217490e"), "فريق الموارد البشرية", "HR Team", "HR_BusinessTrips" },
                    { new Guid("3cdc61fd-a2fe-43b3-9865-3490ea2aede9"), "فريق الموارد البشرية", "HR Team", "HR_Registration" },
                    { new Guid("47e921dc-e233-42b5-8795-bced09195243"), "فريق الموارد البشرية", "HR Team", "HR_Civil" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("23b1deec-a297-4a91-9b72-ebdcc217490e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3cdc61fd-a2fe-43b3-9865-3490ea2aede9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("409a3ac5-8187-4f16-8bed-67f575bbf351"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("47e921dc-e233-42b5-8795-bced09195243"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5ca9b685-1c79-4b3d-a4c8-a51df1f5f8af"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bd353ab2-6773-4c94-baa3-72e07ce17ee8"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1bfd01b-ec37-4548-9fab-6b7bb91f80e2"));
        }
    }
}
