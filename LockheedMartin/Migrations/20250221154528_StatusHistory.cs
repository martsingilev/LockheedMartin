using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LockheedMartin.Migrations
{
    /// <inheritdoc />
    public partial class StatusHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryStatusHistory_AspNetUsers_ChangedById",
                table: "InquiryStatusHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryStatusHistory_Inquiries_InquiryId",
                table: "InquiryStatusHistory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InquiryStatusHistory",
                table: "InquiryStatusHistory");

            migrationBuilder.RenameTable(
                name: "InquiryStatusHistory",
                newName: "StatusHistories");

            migrationBuilder.RenameIndex(
                name: "IX_InquiryStatusHistory_InquiryId",
                table: "StatusHistories",
                newName: "IX_StatusHistories_InquiryId");

            migrationBuilder.RenameIndex(
                name: "IX_InquiryStatusHistory_ChangedById",
                table: "StatusHistories",
                newName: "IX_StatusHistories_ChangedById");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Inquiries",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ChangedById",
                table: "StatusHistories",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StatusHistories",
                table: "StatusHistories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StatusHistories_AspNetUsers_ChangedById",
                table: "StatusHistories",
                column: "ChangedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StatusHistories_Inquiries_InquiryId",
                table: "StatusHistories",
                column: "InquiryId",
                principalTable: "Inquiries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StatusHistories_AspNetUsers_ChangedById",
                table: "StatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_StatusHistories_Inquiries_InquiryId",
                table: "StatusHistories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StatusHistories",
                table: "StatusHistories");

            migrationBuilder.RenameTable(
                name: "StatusHistories",
                newName: "InquiryStatusHistory");

            migrationBuilder.RenameIndex(
                name: "IX_StatusHistories_InquiryId",
                table: "InquiryStatusHistory",
                newName: "IX_InquiryStatusHistory_InquiryId");

            migrationBuilder.RenameIndex(
                name: "IX_StatusHistories_ChangedById",
                table: "InquiryStatusHistory",
                newName: "IX_InquiryStatusHistory_ChangedById");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Inquiries",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "ChangedById",
                table: "InquiryStatusHistory",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_InquiryStatusHistory",
                table: "InquiryStatusHistory",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryStatusHistory_AspNetUsers_ChangedById",
                table: "InquiryStatusHistory",
                column: "ChangedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryStatusHistory_Inquiries_InquiryId",
                table: "InquiryStatusHistory",
                column: "InquiryId",
                principalTable: "Inquiries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
