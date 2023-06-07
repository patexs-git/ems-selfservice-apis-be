using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddingNewPendingOnAndUpdateAction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("06892786-8483-49a7-b094-db563d67d887"),
                column: "IsCommentRequired",
                value: false);

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("97d62075-5408-4466-be79-57397cd15306"), "عمليات رأس المال البشري", "HR Team", "HRServicesBT" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("daa3561b-9476-44c6-960e-f51d355a5a81"), "عمليات رأس المال البشري", "HR Team", "HRServices" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("97d62075-5408-4466-be79-57397cd15306"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("daa3561b-9476-44c6-960e-f51d355a5a81"));

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("06892786-8483-49a7-b094-db563d67d887"),
                column: "IsCommentRequired",
                value: true);
        }
    }
}
