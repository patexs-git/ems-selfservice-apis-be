using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveUnusedPropertiesInTaskAttachment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttachmentDisplaySize",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "AttachmentType",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByDepartmentNameAr",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByDepartmentNameEn",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByEmail",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByEmpId",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByEmployeeNumber",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByJobTitleAr",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByJobTitleEn",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByNameAr",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByNameEn",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByPersonId",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "TaskAttachments");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AttachmentDisplaySize",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AttachmentType",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByDepartmentNameAr",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByDepartmentNameEn",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByEmail",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByEmpId",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByEmployeeNumber",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByJobTitleAr",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByJobTitleEn",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByNameAr",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByNameEn",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByPersonId",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "TaskAttachments",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
