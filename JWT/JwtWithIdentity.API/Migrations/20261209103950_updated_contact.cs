using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JwtWithIdentity.API.Migrations
{
    /// <inheritdoc />
    public partial class updated_contact : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminReply",
                table: "Contacts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReplied",
                table: "Contacts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "RepliedAt",
                table: "Contacts",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminReply",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "IsReplied",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "RepliedAt",
                table: "Contacts");
        }
    }
}
