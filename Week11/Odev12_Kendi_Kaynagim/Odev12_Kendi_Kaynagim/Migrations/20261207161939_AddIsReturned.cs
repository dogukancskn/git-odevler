using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KendiKaynagim.Migrations
{
    /// <inheritdoc />
    public partial class AddIsReturned : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReturned",
                table: "EquipmentLoans",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReturned",
                table: "EquipmentLoans");
        }
    }
}
