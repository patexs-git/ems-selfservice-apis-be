using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveUnUsedPropertiesInRequestAttachment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttachmentType",
                table: "RequestAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByEmployeeNumber",
                table: "RequestAttachments");

            migrationBuilder.DropColumn(
                name: "Url",
                table: "RequestAttachments");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "RequestAttachments");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AttachmentType",
                table: "RequestAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByEmployeeNumber",
                table: "RequestAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Url",
                table: "RequestAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "RequestAttachments",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
