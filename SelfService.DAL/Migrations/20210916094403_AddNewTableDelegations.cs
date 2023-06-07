using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewTableDelegations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Delegations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    DelegateFrom = table.Column<string>(nullable: true),
                    DelegateFromName = table.Column<string>(nullable: true),
                    DelegateTo = table.Column<string>(nullable: true),
                    DelegateToName = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: true),
                    EndDate = table.Column<DateTime>(nullable: true),
                    LeaveId = table.Column<string>(nullable: true),
                    LeaveType = table.Column<string>(nullable: true),
                    LeaveTypeNameEn = table.Column<string>(nullable: true),
                    LeaveTypeNameAr = table.Column<string>(nullable: true),
                    LeaveActionType = table.Column<string>(nullable: true),
                    DelegateType = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Delegations", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Delegations");
        }
    }
}
