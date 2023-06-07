using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingOncodesAndactionscodetamheerservice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("cf5cfb3d-7d00-4853-86bd-0741c38f4b45"), "HCDGSUPPORT", "دعم وكيل رأس المال البشرى", "HCDG Support", "PRIMARY", false, false, true, false, "دعم وكيل رأس المال البشرى", "HCDG Support", "HCDG Support", "GREEN" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("3de029f4-458f-4dff-888b-73e9213e2519"), "شريك الاعمال", "HPBR Pool", "HPBR" },
                    { new Guid("46f12e94-6468-493c-82f3-d1e16d245137"), "تخطيط القوى العاملة", "OD Pool", "OD" },
                    { new Guid("857ae4ee-a585-44d5-96ca-7ef4e6da5295"), "برامج التوظيف الخاصة", "On Boarding Pool", "OnBoarding" },
                    { new Guid("246efa41-c477-4928-9a58-61bdd110ffc5"), "وكيل رأس المال البشرى", "HCDG", "HCDG" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("cf5cfb3d-7d00-4853-86bd-0741c38f4b45"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("246efa41-c477-4928-9a58-61bdd110ffc5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3de029f4-458f-4dff-888b-73e9213e2519"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("46f12e94-6468-493c-82f3-d1e16d245137"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("857ae4ee-a585-44d5-96ca-7ef4e6da5295"));
        }
    }
}
