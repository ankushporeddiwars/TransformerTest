using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MasterTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HVVoltage",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "LVVoltage",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "ManufacturingYear",
                table: "TransformerTests");

            migrationBuilder.RenameColumn(
                name: "Taps",
                table: "TransformerTests",
                newName: "Phase");

            migrationBuilder.RenameColumn(
                name: "RatingUnit",
                table: "TransformerTests",
                newName: "WindingSecondary");

            migrationBuilder.RenameColumn(
                name: "LV_AcceptanceLimit",
                table: "TransformerTests",
                newName: "TolerenceImpedence");

            migrationBuilder.AlterColumn<bool>(
                name: "SerialNumber",
                table: "TransformerTests",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Rating",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "CreatedDate",
                table: "TransformerTests",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<decimal>(
                name: "AcceptanceCriteriavoltageRatio",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AcceptanceTolerence",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CTRatio",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CTRatioIOVT",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CTRatioLoadLoss",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Conditions",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DesignData",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "Efficiency",
                table: "TransformerTests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "FrqIOVT",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GuaranteedImpedence",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GuaranteedLoadLoss100",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GuaranteedLoadLoss50",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "HV_IOVT",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HV_Unit",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InsulationTime",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "KVA",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LV_IOVT",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LV_Unit",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NoLoadCurrent",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NoLoadLoass",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OilQuantity",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "PODate",
                table: "TransformerTests",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<string>(
                name: "PTRatio",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PTRatioIOVT",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PTRatioLoadLoss",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PoNumber",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PrimaryCurrent",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PrimaryFour",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrimaryOne",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrimaryThree",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrimaryTwo",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrimaryVoltage",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "RefTemprature",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceStandard",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReviewedBy",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Root",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SecondaryCurrent",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SecondaryFour",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SecondaryKVA",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SecondaryOne",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SecondaryThree",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SecondaryTwo",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SecondaryVoltage",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "StarRating",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TapChanger",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TapProvided",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TempRise",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TemperatureWinding",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TemplateName",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "TestDate",
                table: "TransformerTests",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<decimal>(
                name: "Time",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TimeVoltageTest",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TotalLoss",
                table: "TransformerTests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TotalLossCheckBox100",
                table: "TransformerTests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TotalLossCheckBox75",
                table: "TransformerTests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "TransfomerQty",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Voltage",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VoltageIn",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VoltageSteps",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VoltageTo",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Winding",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WindingMaterial",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WindingPrimary",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WindingVariation",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MasterData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Keyword = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterData", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MasterData");

            migrationBuilder.DropColumn(
                name: "AcceptanceCriteriavoltageRatio",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "AcceptanceTolerence",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "CTRatio",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "CTRatioIOVT",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "CTRatioLoadLoss",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "Conditions",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "DesignData",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "Efficiency",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "FrqIOVT",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "GuaranteedImpedence",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "GuaranteedLoadLoss100",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "GuaranteedLoadLoss50",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "HV_IOVT",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "HV_Unit",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "InsulationTime",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "KVA",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "LV_IOVT",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "LV_Unit",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "NoLoadCurrent",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "NoLoadLoass",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "OilQuantity",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PODate",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PTRatio",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PTRatioIOVT",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PTRatioLoadLoss",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PoNumber",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PrimaryCurrent",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PrimaryFour",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PrimaryOne",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PrimaryThree",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PrimaryTwo",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "PrimaryVoltage",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "RefTemprature",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "ReferenceStandard",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "ReviewedBy",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "Root",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "SecondaryCurrent",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "SecondaryFour",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "SecondaryKVA",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "SecondaryOne",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "SecondaryThree",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "SecondaryTwo",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "SecondaryVoltage",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "StarRating",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TapChanger",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TapProvided",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TempRise",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TemperatureWinding",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TemplateName",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TestDate",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "Time",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TimeVoltageTest",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TotalLoss",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TotalLossCheckBox100",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TotalLossCheckBox75",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "TransfomerQty",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "Voltage",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "VoltageIn",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "VoltageSteps",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "VoltageTo",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "Winding",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "WindingMaterial",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "WindingPrimary",
                table: "TransformerTests");

            migrationBuilder.DropColumn(
                name: "WindingVariation",
                table: "TransformerTests");

            migrationBuilder.RenameColumn(
                name: "WindingSecondary",
                table: "TransformerTests",
                newName: "RatingUnit");

            migrationBuilder.RenameColumn(
                name: "TolerenceImpedence",
                table: "TransformerTests",
                newName: "LV_AcceptanceLimit");

            migrationBuilder.RenameColumn(
                name: "Phase",
                table: "TransformerTests",
                newName: "Taps");

            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<decimal>(
                name: "Rating",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "TransformerTests",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<int>(
                name: "HVVoltage",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LVVoltage",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ManufacturingYear",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
