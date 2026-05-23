using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "note4",
                table: "torder_TAT",
                newName: "Note4");

            migrationBuilder.RenameColumn(
                name: "note3",
                table: "torder_TAT",
                newName: "Note3");

            migrationBuilder.RenameColumn(
                name: "note2",
                table: "torder_TAT",
                newName: "Note2");

            migrationBuilder.RenameColumn(
                name: "note1",
                table: "torder_TAT",
                newName: "Note1");

            migrationBuilder.AlterColumn<string>(
                name: "Tap",
                table: "WindingResistanceTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TimeVoltageTest",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Time",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Note4",
                table: "torder_TAT",
                newName: "note4");

            migrationBuilder.RenameColumn(
                name: "Note3",
                table: "torder_TAT",
                newName: "note3");

            migrationBuilder.RenameColumn(
                name: "Note2",
                table: "torder_TAT",
                newName: "note2");

            migrationBuilder.RenameColumn(
                name: "Note1",
                table: "torder_TAT",
                newName: "note1");

            migrationBuilder.AlterColumn<string>(
                name: "Tap",
                table: "WindingResistanceTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "TimeVoltageTest",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Time",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
