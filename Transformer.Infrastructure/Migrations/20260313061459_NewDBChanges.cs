using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NewDBChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HVtoLV",
                table: "TransformerTests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HvtoE",
                table: "TransformerTests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LVtoE",
                table: "TransformerTests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HVtoLV",
                table: "DesignDataEntities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HvtoE",
                table: "DesignDataEntities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LVtoE",
                table: "DesignDataEntities",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HVtoLV",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "HvtoE",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "LVtoE",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "HVtoLV",
                table: "DesignDataEntities");

            migrationBuilder.DropColumn(
                name: "HvtoE",
                table: "DesignDataEntities");

            migrationBuilder.DropColumn(
                name: "LVtoE",
                table: "DesignDataEntities");
        }
    }
}
