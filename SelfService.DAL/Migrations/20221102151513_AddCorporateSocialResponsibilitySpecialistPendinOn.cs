using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddCorporateSocialResponsibilitySpecialistPendinOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[,]
                {
                    { new Guid("a2885e7e-c53b-4014-bb5a-fd07fdf26a95"), "SEND", "إرسال", "Send", null, false, false, false, false, "إرسال", "Send", "Send", "GREEN2" },
                    { new Guid("11f78418-4c36-425b-82d8-4aaf3e3d3612"), "CANCEL_REQUEST", "إلغاء الطلب", "Cancel Request", null, false, false, false, false, "إلغاء الطلب", "Cancel Request", "Cancel Request", "GREEN2" },
                    { new Guid("683de6f1-3a70-4887-94cb-e96f9f8c23e8"), "SEND_UPDATED_INFO", "إرسال البيانات الحديثة", "Send Updated Information", null, false, false, false, false, "إرسال البيانات الحديثة", "Send Updated Information", "Send Updated Information", "GREEN2" },
                    { new Guid("7ab6f3d0-f3d0-4d15-8b4f-120f84fa9217"), "HOLD_RESUME", "تعليق الطلب / استكمال الطلب", "Hold / Resume", null, false, false, false, false, "تعليق الطلب / استكمال الطلب", "Hold / Resume", "Hold / Resume", "GREEN2" }
                });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("af135e92-c92b-4c4c-8a6e-37071793df9b"), "أخصائي المسؤولية الاجتماعية للشركات", "Corporate SocialResponsibility Specialist", "CorporateSocialResponsibilitySpecialist" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("11f78418-4c36-425b-82d8-4aaf3e3d3612"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("683de6f1-3a70-4887-94cb-e96f9f8c23e8"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("7ab6f3d0-f3d0-4d15-8b4f-120f84fa9217"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("a2885e7e-c53b-4014-bb5a-fd07fdf26a95"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("af135e92-c92b-4c4c-8a6e-37071793df9b"));
        }
    }
}
