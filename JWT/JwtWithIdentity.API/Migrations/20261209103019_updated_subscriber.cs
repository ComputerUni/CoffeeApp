using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JwtWithIdentity.API.Migrations
{
    /// <inheritdoc />
    public partial class updated_subscriber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSpecialOffer",
                table: "Subscribers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSpecialOffer",
                table: "Subscribers");
        }
    }
}
