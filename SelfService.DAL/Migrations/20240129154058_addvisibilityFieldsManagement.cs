using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addvisibilityFieldsManagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ServiceFieldsVisibilityManagements",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldId = table.Column<string>(nullable: true),
                    ServiceId = table.Column<Guid>(nullable: false),
                    VisibilityCode = table.Column<string>(nullable: true),
                    VisibilityValue = table.Column<string>(type: "nvarchar(MAX)", nullable: true),
                    VisibilityManagementId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceFieldsVisibilityManagements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceFieldsVisibilityManagements_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServiceFieldsVisibilityManagements_VisibilityManagement_VisibilityManagementId",
                        column: x => x.VisibilityManagementId,
                        principalTable: "VisibilityManagement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceFieldsVisibilityManagements_ServiceId",
                table: "ServiceFieldsVisibilityManagements",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceFieldsVisibilityManagements_VisibilityManagementId",
                table: "ServiceFieldsVisibilityManagements",
                column: "VisibilityManagementId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServiceFieldsVisibilityManagements");
        }
    }
}
