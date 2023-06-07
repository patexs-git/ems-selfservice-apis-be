using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddColsToJobApplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsRecruiterSelected",
                table: "JobApplication",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "JobApplication",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "JobApplication");

            migrationBuilder.AlterColumn<bool>(
                name: "IsRecruiterSelected",
                table: "JobApplication",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldNullable: true);
        }
    }
}
