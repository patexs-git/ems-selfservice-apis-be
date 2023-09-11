using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingOnTrainingSupport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EMSGroups",
                keyColumn: "Id",
                keyValue: new Guid("d1fb0c7e-e7d7-4e1e-885c-171149b1b1dc"));

            migrationBuilder.AddColumn<string>(
                name: "Grade",
                table: "EMSRotationFlows",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasFinanicalImpact",
                table: "EMSRotationFlows",
                nullable: true);

            migrationBuilder.InsertData(
                table: "EMSGroups",
                columns: new[] { "Id", "Code", "NameAr", "NameEn" },
                values: new object[] { new Guid("882ea42e-1881-4b1d-b191-94124088eb11"), "EMSGMTalentManagementAndPerformance", "المدير العام للمواهب والأداء", "GM of Talent & Performance" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير عام", "General Manager" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7144dd02-ba58-4f82-9005-51bc9bda03e4"),
                column: "NameAr",
                value: "فريق الطلب");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eec9237e-9d2d-426c-85ee-7263454e18d5"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "رئيس التدريب", "LMS Section Head" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("d1fb0c7e-e7d7-4e1e-885c-171149b1b1dc"), "المدير العام للمواهب والأداء", "GM of Talent & Performance", "EMSGMTalentManagementAndPerformance" },
                    { new Guid("6153118e-33f3-456a-8bdd-210d506c754d"), "نائب المحافظ", "Deputy Governor HR", "EMSDeputyGovernorHR" },
                    { new Guid("ff8546b0-f11a-4977-ab6f-cc77762fc09f"), "أخصائي دعم التدريب", "Training Support Specialist", "TrainingSupport" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EMSServiceGroups",
                keyColumn: "Id",
                keyValue: new Guid("7f7d81ce-c9fd-429e-ab9b-9b006542f871"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6153118e-33f3-456a-8bdd-210d506c754d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d1fb0c7e-e7d7-4e1e-885c-171149b1b1dc"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ff8546b0-f11a-4977-ab6f-cc77762fc09f"));

            migrationBuilder.DeleteData(
                table: "EMSGroups",
                keyColumn: "Id",
                keyValue: new Guid("882ea42e-1881-4b1d-b191-94124088eb11"));

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "EMSRotationFlows");

            migrationBuilder.DropColumn(
                name: "HasFinanicalImpact",
                table: "EMSRotationFlows");

            migrationBuilder.InsertData(
                table: "EMSGroups",
                columns: new[] { "Id", "Code", "NameAr", "NameEn" },
                values: new object[] { new Guid("d1fb0c7e-e7d7-4e1e-885c-171149b1b1dc"), "EMSGMTalentManagementAndPerformance", "المدير العام للمواهب والأداء", "GM of Talent & Performance" });

            migrationBuilder.InsertData(
                table: "EMSServiceGroups",
                columns: new[] { "Id", "EMSGroupId", "EMSServiceId" },
                values: new object[] { new Guid("7f7d81ce-c9fd-429e-ab9b-9b006542f871"), new Guid("882ea42e-1881-4b1d-b191-94124088eb11"), new Guid("43bc92f9-613e-44fb-adea-d517a4f85049") });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير عام التطبيقات الأساسية", "Core Impacted Applications GM" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7144dd02-ba58-4f82-9005-51bc9bda03e4"),
                column: "NameAr",
                value: "فريق طلبات التغيير");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eec9237e-9d2d-426c-85ee-7263454e18d5"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير عام الأكاديمية", "Academy General Manager" });
        }
    }
}
