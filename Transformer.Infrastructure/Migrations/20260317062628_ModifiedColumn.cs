using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModifiedColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TemplateID",
                table: "TransformerTests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Booster",
                table: "DesignDataEntities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nomnl2",
                table: "DesignDataEntities",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TemplateID",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "Booster",
                table: "DesignDataEntities");

            migrationBuilder.DropColumn(
                name: "Nomnl2",
                table: "DesignDataEntities");
        }
    }
}
