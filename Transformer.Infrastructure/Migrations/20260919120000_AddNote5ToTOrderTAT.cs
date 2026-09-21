using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNote5ToTOrderTAT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Note5",
                table: "torder_TAT",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Note5",
                table: "torder_TAT");
        }
    }
}
