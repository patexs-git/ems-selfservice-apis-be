using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddMobilityIndexTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMSMobilityIndexConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EMSMobIndexConfigDetail = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSMobilityIndexConfigurations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "EMSMobilityIndexConfigurations",
                columns: new[] { "Id", "CreatedById", "CreatedByName", "CreatedDate", "EMSMobIndexConfigDetail", "IsDeleted", "ModifiedById", "ModifiedByName", "ModifiedDate" },
                values: new object[] { new Guid("bb5509d7-1f2a-4435-8ea2-8f1845d53a9b"), null, null, null, "", false, null, null, null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMSMobilityIndexConfigurations");
        }
    }
}
