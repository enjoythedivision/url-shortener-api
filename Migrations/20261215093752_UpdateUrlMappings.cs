using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UrlShortenerApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUrlMappings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ShortUrls",
                table: "ShortUrls");

            migrationBuilder.RenameTable(
                name: "ShortUrls",
                newName: "UrlMappings");

            migrationBuilder.RenameColumn(
                name: "ShortCode",
                table: "UrlMappings",
                newName: "Code");

            migrationBuilder.RenameIndex(
                name: "IX_ShortUrls_ShortCode",
                table: "UrlMappings",
                newName: "IX_UrlMappings_Code");

            migrationBuilder.AlterColumn<string>(
                name: "OriginalUrl",
                table: "UrlMappings",
                type: "nvarchar(2048)",
                maxLength: 2048,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "UrlMappings",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UrlMappings",
                table: "UrlMappings",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UrlMappings",
                table: "UrlMappings");

            migrationBuilder.RenameTable(
                name: "UrlMappings",
                newName: "ShortUrls");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "ShortUrls",
                newName: "ShortCode");

            migrationBuilder.RenameIndex(
                name: "IX_UrlMappings_Code",
                table: "ShortUrls",
                newName: "IX_ShortUrls_ShortCode");

            migrationBuilder.AlterColumn<string>(
                name: "OriginalUrl",
                table: "ShortUrls",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2048)",
                oldMaxLength: 2048);

            migrationBuilder.AlterColumn<string>(
                name: "ShortCode",
                table: "ShortUrls",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(6)",
                oldMaxLength: 6);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShortUrls",
                table: "ShortUrls",
                column: "Id");
        }
    }
}
