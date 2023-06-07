using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewPendingOnRequests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("d98d14f6-de2b-4583-abec-78857dc1c321"), "امين مستودع", "Receiving yard officer/Warehouse Keeper", "WarehouseKeeper" },
                    { new Guid("1a57d7dd-804e-4bcb-a694-3d1f3b7953f6"), "مدير الادارة الطالبة", "Requested Department Manager", "DepartmentManager" },
                    { new Guid("d63959dc-a762-4724-88a6-d6b6a9fb3c9e"), "العضو الفني", "Technical member", "TechnicalMember" },
                    { new Guid("0bd82986-06ef-43cd-bcb7-c7b6f06470b3"), "مدير المستودع", "Warehouse manager", "WarehouseManager" },
                    { new Guid("1113aab7-7273-4215-9895-8126050adebd"), "المستلم", "Receiver", "Receiver" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0bd82986-06ef-43cd-bcb7-c7b6f06470b3"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1113aab7-7273-4215-9895-8126050adebd"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1a57d7dd-804e-4bcb-a694-3d1f3b7953f6"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d63959dc-a762-4724-88a6-d6b6a9fb3c9e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d98d14f6-de2b-4583-abec-78857dc1c321"));
        }
    }
}
