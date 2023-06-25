using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addNewPendingOnCOdes_As_Per_uday_request : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("cf189b8f-b8e0-4189-88c7-59c71123aabc"));

            migrationBuilder.AlterColumn<float>(
                name: "Percentage",
                table: "TransportationConfigurations",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "Percentage",
                table: "RelocationConfigurations",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "Percentage",
                table: "K9Configurations",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "Percentage",
                table: "HousingConfigurations",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "Percentage",
                table: "FieldPortAllowanceConfigurations",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "Percentage",
                table: "DistantLocationConfigurations",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f030864a-3a04-4109-860e-9ffd17428d9b"),
                column: "NameAr",
                value: "شريك الأعمال");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("cbfc0905-99d3-4c3a-931d-d42f6907d6a6"), "فريق تنفيذ استثناء امنى", "Secuirty Exception Execution Team", "ExecutionTeam_Sec_Exception" },
                    { new Guid("42207da6-74d3-4e51-bd48-91d01dc4464a"), "فريق التنفيذ عن بعد لعمليات الأمن", "Security Operation Remote Execution Team", "ExecutionTeam_Sec_Operation_Remote" },
                    { new Guid("dab80072-51ad-4ee4-adff-1848ecc1e22b"), "فريق تنفيذ نقطة النهاية الأمنية", "Security Endpoint Execution Team", "ExecutionTeam_Sec_Endpoint" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("42207da6-74d3-4e51-bd48-91d01dc4464a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cbfc0905-99d3-4c3a-931d-d42f6907d6a6"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dab80072-51ad-4ee4-adff-1848ecc1e22b"));

            migrationBuilder.AlterColumn<int>(
                name: "Percentage",
                table: "TransportationConfigurations",
                type: "int",
                nullable: true,
                oldClrType: typeof(float),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Percentage",
                table: "RelocationConfigurations",
                type: "int",
                nullable: true,
                oldClrType: typeof(float),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Percentage",
                table: "K9Configurations",
                type: "int",
                nullable: true,
                oldClrType: typeof(float),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Percentage",
                table: "HousingConfigurations",
                type: "int",
                nullable: true,
                oldClrType: typeof(float),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Percentage",
                table: "FieldPortAllowanceConfigurations",
                type: "int",
                nullable: true,
                oldClrType: typeof(float),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Percentage",
                table: "DistantLocationConfigurations",
                type: "int",
                nullable: true,
                oldClrType: typeof(float),
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("cf189b8f-b8e0-4189-88c7-59c71123aabc"), "CONSULT", "شاور", "Consult", "PRIMARY", false, true, false, false, "شاور", "Consult", "Consult", "GREEN" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f030864a-3a04-4109-860e-9ffd17428d9b"),
                column: "NameAr",
                value: "شريك الأعمال لرأس المال البشري");
        }
    }
}
