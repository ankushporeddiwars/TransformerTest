using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SyncWithDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransformerName",
                table: "TransformerTests");

            migrationBuilder.AddColumn<string>(
                name: "ConfirmPassword",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Designation",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SecurityAnswer",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SecurityQuestion",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "WindingVariation",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "WindingSecondary",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "WindingPrimary",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "WindingMaterial",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Winding",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Vector",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "TimeVoltageTest",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TemplateName",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "TapProvided",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TapChanger",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StarRating",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SecondaryTwo",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SecondaryThree",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SecondaryOne",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SecondaryFour",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Root",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ReviewedBy",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "ReferenceStandard",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "RefTemprature",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PrimaryTwo",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PrimaryThree",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PrimaryOne",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PrimaryFour",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PTRatioLoadLoss",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PTRatioIOVT",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PTRatio",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoLoadLoass",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoLoadCurrent",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "LV_Unit",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "LV_TestCurrent",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "LV_1W",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LV_1V",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LV_1U",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "InsulationTime",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "HV_Unit",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "HV_TestCurrent",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "HV_AcceptanceLimit",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HV_1W",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HV_1V",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HV_1U",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Cooling",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Conditions",
                table: "TransformerTests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "CTRatioLoadLoss",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CTRatioIOVT",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CTRatio",
                table: "TransformerTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AcceptanceTolerence",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AcceptanceCriteriavoltageRatio",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "DesignDataEntities",
                columns: table => new
                {
                    DesignId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ReferenceStandard = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    StarRating = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Frequency = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Phase = table.Column<int>(type: "int", nullable: false),
                    Winding = table.Column<int>(type: "int", nullable: true),
                    Vector = table.Column<int>(type: "int", nullable: false),
                    Cooling = table.Column<int>(type: "int", nullable: false),
                    WindingPrimary = table.Column<int>(type: "int", nullable: false),
                    WindingSecondary = table.Column<int>(type: "int", nullable: false),
                    PrimaryOne = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryTwo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryThree = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryFour = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryOne = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryTwo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryFour = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryThree = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Root = table.Column<int>(type: "int", nullable: true),
                    WindingMaterial = table.Column<int>(type: "int", nullable: true),
                    KVA = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrimaryVoltage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrimaryCurrent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SecondaryKVA = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SecondaryVoltage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SecondaryCurrent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TempRise = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefTemprature = table.Column<int>(type: "int", nullable: true),
                    TemperatureWinding = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OilQuantity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TapChanger = table.Column<int>(type: "int", nullable: true),
                    TapProvided = table.Column<int>(type: "int", nullable: true),
                    WindingVariation = table.Column<int>(type: "int", nullable: true),
                    Voltage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VoltageTo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VoltageIn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VoltageSteps = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HV_Unit = table.Column<int>(type: "int", nullable: true),
                    LV_Unit = table.Column<int>(type: "int", nullable: true),
                    HV_1U = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HV_1V = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HV_1W = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LV_1U = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LV_1V = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LV_1W = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HV_TestCurrent = table.Column<int>(type: "int", nullable: false),
                    LV_TestCurrent = table.Column<int>(type: "int", nullable: false),
                    ResistanceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcceptanceCriteriavoltageRatio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsulationTime = table.Column<int>(type: "int", nullable: true),
                    HV_AcceptanceLimit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcceptanceTolerence = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoLoadLoass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoLoadCurrent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PTRatio = table.Column<int>(type: "int", nullable: true),
                    CTRatio = table.Column<int>(type: "int", nullable: true),
                    GuaranteedLoadLoss50 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GuaranteedLoadLoss100 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GuaranteedImpedence = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TolerenceImpedence = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PTRatioLoadLoss = table.Column<int>(type: "int", nullable: true),
                    CTRatioLoadLoss = table.Column<int>(type: "int", nullable: true),
                    TotalLossCheckBox100 = table.Column<bool>(type: "bit", nullable: false),
                    TotalLossCheckBox75 = table.Column<bool>(type: "bit", nullable: false),
                    FrqIOVT = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Time = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CTRatioIOVT = table.Column<int>(type: "int", nullable: true),
                    PTRatioIOVT = table.Column<int>(type: "int", nullable: true),
                    TimeVoltageTest = table.Column<int>(type: "int", nullable: true),
                    HV_IOVT = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LV_IOVT = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DesignDataEntities", x => x.DesignId);
                });

            migrationBuilder.CreateTable(
                name: "HighVoltageTests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransformerTestId = table.Column<int>(type: "int", nullable: false),
                    TestVoltage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TestDuration = table.Column<int>(type: "int", nullable: true),
                    TestType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Passed = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HighVoltageTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HighVoltageTests_TransformerTests_TransformerTestId",
                        column: x => x.TransformerTestId,
                        principalTable: "TransformerTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InducedOverVoltageTests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransformerTestId = table.Column<int>(type: "int", nullable: false),
                    Frequency = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Time = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CTRatio = table.Column<int>(type: "int", nullable: true),
                    PTRatio = table.Column<int>(type: "int", nullable: true),
                    TimeVoltageTest = table.Column<int>(type: "int", nullable: true),
                    HV_IOVT = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LV_IOVT = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AppliedVoltage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InducedOverVoltageTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InducedOverVoltageTests_TransformerTests_TransformerTestId",
                        column: x => x.TransformerTestId,
                        principalTable: "TransformerTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InstrumentSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InstrumentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InstrumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConnectionString = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ComPort = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaudRate = table.Column<int>(type: "int", nullable: false),
                    DataBits = table.Column<int>(type: "int", nullable: false),
                    Parity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StopBits = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Timeout = table.Column<int>(type: "int", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    CalibrationDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CalibrationDueDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InsulationTests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransformerTestId = table.Column<int>(type: "int", nullable: false),
                    InsulationTime = table.Column<int>(type: "int", nullable: true),
                    HV_AcceptanceLimit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcceptanceTolerance = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResistanceValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsulationTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InsulationTests_TransformerTests_TransformerTestId",
                        column: x => x.TransformerTestId,
                        principalTable: "TransformerTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LoadLossTests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransformerTestId = table.Column<int>(type: "int", nullable: false),
                    GuaranteedLoadLoss50 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GuaranteedLoadLoss100 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GuaranteedImpedance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ToleranceImpedance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PTRatio = table.Column<int>(type: "int", nullable: true),
                    CTRatio = table.Column<int>(type: "int", nullable: true),
                    TotalLossCheckBox100 = table.Column<bool>(type: "bit", nullable: false),
                    TotalLossCheckBox75 = table.Column<bool>(type: "bit", nullable: false),
                    MeasuredLoss = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MeasuredImpedance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoadLossTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoadLossTests_TransformerTests_TransformerTestId",
                        column: x => x.TransformerTestId,
                        principalTable: "TransformerTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Lots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MainID = table.Column<int>(type: "int", nullable: false),
                    LotName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalTransformers = table.Column<int>(type: "int", nullable: false),
                    CompletedTransformers = table.Column<int>(type: "int", nullable: false),
                    UnderTestTransformers = table.Column<int>(type: "int", nullable: false),
                    TestDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AutoGenerateSerial = table.Column<bool>(type: "bit", nullable: false),
                    SerialPrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lots", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NoLoadLossTests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransformerTestId = table.Column<int>(type: "int", nullable: false),
                    NoLoadLoss = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoLoadCurrent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PTRatio = table.Column<int>(type: "int", nullable: true),
                    CTRatio = table.Column<int>(type: "int", nullable: true),
                    Voltage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Current = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Power = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NoLoadLossTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NoLoadLossTests_TransformerTests_TransformerTestId",
                        column: x => x.TransformerTestId,
                        principalTable: "TransformerTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportHeaders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReportTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReportSubtitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShowLogo = table.Column<bool>(type: "bit", nullable: false),
                    LogoPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShowDate = table.Column<bool>(type: "bit", nullable: false),
                    ShowPageNumber = table.Column<bool>(type: "bit", nullable: false),
                    FooterText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportHeaders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TemperatureRiseTests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransformerTestId = table.Column<int>(type: "int", nullable: false),
                    TestKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SupplyWinding = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShortCircuitWinding = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CoolingType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RatedCurrent = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    TapPosition = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TopOilRiseLimit = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    WindingRiseLimit = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    HotSpotRiseLimit = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    NoLoadLoss = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    LoadLoss = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    TotalLoss = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    PTRatio = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CTRatio = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Frequency = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HotSpotFactor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WiringType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TestInterval = table.Column<int>(type: "int", nullable: false),
                    CoolerCount = table.Column<int>(type: "int", nullable: false),
                    HasT4Sensor = table.Column<bool>(type: "bit", nullable: false),
                    UsePowerAnalyzer = table.Column<bool>(type: "bit", nullable: false),
                    Use2WattMeter = table.Column<bool>(type: "bit", nullable: false),
                    HasWaterCooling = table.Column<bool>(type: "bit", nullable: false),
                    HasNoCooler = table.Column<bool>(type: "bit", nullable: false),
                    TestPassed = table.Column<bool>(type: "bit", nullable: false),
                    AcceptanceCheck = table.Column<bool>(type: "bit", nullable: false),
                    AcceptanceCriteria = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReferenceStandard = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EditPageNumbers = table.Column<bool>(type: "bit", nullable: false),
                    StartPageNumber = table.Column<int>(type: "int", nullable: false),
                    TotalPageNumbers = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemperatureRiseTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TemperatureRiseTests_TransformerTests_TransformerTestId",
                        column: x => x.TransformerTestId,
                        principalTable: "TransformerTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrippingSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrippingSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VoltageRatioTests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransformerTestId = table.Column<int>(type: "int", nullable: false),
                    AcceptanceCriteria = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HVVoltage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LVVoltage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Ratio = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoltageRatioTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VoltageRatioTests_TransformerTests_TransformerTestId",
                        column: x => x.TransformerTestId,
                        principalTable: "TransformerTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WindingResistanceTests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransformerTestId = table.Column<int>(type: "int", nullable: false),
                    HV_Unit = table.Column<int>(type: "int", nullable: true),
                    LV_Unit = table.Column<int>(type: "int", nullable: true),
                    HV_1U = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HV_1V = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HV_1W = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LV_1U = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LV_1V = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LV_1W = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HV_TestCurrent = table.Column<int>(type: "int", nullable: false),
                    LV_TestCurrent = table.Column<int>(type: "int", nullable: false),
                    ResistanceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WindingResistanceTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WindingResistanceTests_TransformerTests_TransformerTestId",
                        column: x => x.TransformerTestId,
                        principalTable: "TransformerTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LotTransformers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LotId = table.Column<int>(type: "int", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LotNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransformerTestId = table.Column<int>(type: "int", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LotTransformers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LotTransformers_Lots_LotId",
                        column: x => x.LotId,
                        principalTable: "Lots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LotTransformers_TransformerTests_TransformerTestId",
                        column: x => x.TransformerTestId,
                        principalTable: "TransformerTests",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ResistanceMeasurements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemperatureRiseTestId = table.Column<int>(type: "int", nullable: false),
                    MeasurementType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    R0Value = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    ResistanceInterval = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Phase = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Winding = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ResistanceValue = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    CoolResistance1 = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    CoolResistance2 = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    CoolResistance3 = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    TapNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CoolResEnabled = table.Column<bool>(type: "bit", nullable: false),
                    Channel1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Channel2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LV1Selected = table.Column<bool>(type: "bit", nullable: false),
                    LV2Selected = table.Column<bool>(type: "bit", nullable: false),
                    ChannelEnabled = table.Column<bool>(type: "bit", nullable: false),
                    StartTime = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EditPageNumbers = table.Column<bool>(type: "bit", nullable: false),
                    StartPageNumber = table.Column<int>(type: "int", nullable: false),
                    TotalPageNumbers = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResistanceMeasurements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResistanceMeasurements_TemperatureRiseTests_TemperatureRiseTestId",
                        column: x => x.TemperatureRiseTestId,
                        principalTable: "TemperatureRiseTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TemperatureDeterminations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemperatureRiseTestId = table.Column<int>(type: "int", nullable: false),
                    Temperature1Header = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Temperature2Header = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HeaderChange = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EditPageNumbers = table.Column<bool>(type: "bit", nullable: false),
                    StartPageNumber = table.Column<int>(type: "int", nullable: false),
                    TotalPageNumbers = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemperatureDeterminations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TemperatureDeterminations_TemperatureRiseTests_TemperatureRiseTestId",
                        column: x => x.TemperatureRiseTestId,
                        principalTable: "TemperatureRiseTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TemperatureRiseTestReadings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemperatureRiseTestId = table.Column<int>(type: "int", nullable: false),
                    ReadingTime = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ReadingType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    PowerKW = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    AverageVoltage = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    AverageCurrent = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Temperature1 = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Temperature2 = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Temperature3 = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Temperature4 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    AverageTemperature = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    TopOilTemperature = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    TopOilTemperature2 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    TopOilTemperature3 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    AverageTopOilTemperature = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    TopOilRise = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    CoolerInletTemp1 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    CoolerOutletTemp1 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    CoolerInletTemp2 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    CoolerOutletTemp2 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    CoolerInletTemp3 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    CoolerOutletTemp3 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    WaterInletTemp1 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    WaterOutletTemp1 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    WaterInletTemp2 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    WaterOutletTemp2 = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemperatureRiseTestReadings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TemperatureRiseTestReadings_TemperatureRiseTests_TemperatureRiseTestId",
                        column: x => x.TemperatureRiseTestId,
                        principalTable: "TemperatureRiseTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ResistanceMeasurementReadings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResistanceMeasurementId = table.Column<int>(type: "int", nullable: false),
                    ReadingTime = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ResistanceValue = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    Temperature = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResistanceMeasurementReadings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResistanceMeasurementReadings_ResistanceMeasurements_ResistanceMeasurementId",
                        column: x => x.ResistanceMeasurementId,
                        principalTable: "ResistanceMeasurements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TemperatureDeterminationReadings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemperatureDeterminationId = table.Column<int>(type: "int", nullable: false),
                    Winding = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ColdResistance = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    ColdTemperature = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HotResistance = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    AmbientTemperature = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MeanTemperatureRise = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CorrectedTemperatureRise = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LimitValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Result = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemperatureDeterminationReadings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TemperatureDeterminationReadings_TemperatureDeterminations_TemperatureDeterminationId",
                        column: x => x.TemperatureDeterminationId,
                        principalTable: "TemperatureDeterminations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HighVoltageTests_TransformerTestId",
                table: "HighVoltageTests",
                column: "TransformerTestId");

            migrationBuilder.CreateIndex(
                name: "IX_InducedOverVoltageTests_TransformerTestId",
                table: "InducedOverVoltageTests",
                column: "TransformerTestId");

            migrationBuilder.CreateIndex(
                name: "IX_InsulationTests_TransformerTestId",
                table: "InsulationTests",
                column: "TransformerTestId");

            migrationBuilder.CreateIndex(
                name: "IX_LoadLossTests_TransformerTestId",
                table: "LoadLossTests",
                column: "TransformerTestId");

            migrationBuilder.CreateIndex(
                name: "IX_LotTransformers_LotId",
                table: "LotTransformers",
                column: "LotId");

            migrationBuilder.CreateIndex(
                name: "IX_LotTransformers_TransformerTestId",
                table: "LotTransformers",
                column: "TransformerTestId");

            migrationBuilder.CreateIndex(
                name: "IX_NoLoadLossTests_TransformerTestId",
                table: "NoLoadLossTests",
                column: "TransformerTestId");

            migrationBuilder.CreateIndex(
                name: "IX_ResistanceMeasurementReadings_ResistanceMeasurementId",
                table: "ResistanceMeasurementReadings",
                column: "ResistanceMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_ResistanceMeasurements_TemperatureRiseTestId",
                table: "ResistanceMeasurements",
                column: "TemperatureRiseTestId");

            migrationBuilder.CreateIndex(
                name: "IX_TemperatureDeterminationReadings_TemperatureDeterminationId",
                table: "TemperatureDeterminationReadings",
                column: "TemperatureDeterminationId");

            migrationBuilder.CreateIndex(
                name: "IX_TemperatureDeterminations_TemperatureRiseTestId",
                table: "TemperatureDeterminations",
                column: "TemperatureRiseTestId");

            migrationBuilder.CreateIndex(
                name: "IX_TemperatureRiseTestReadings_TemperatureRiseTestId",
                table: "TemperatureRiseTestReadings",
                column: "TemperatureRiseTestId");

            migrationBuilder.CreateIndex(
                name: "IX_TemperatureRiseTests_TransformerTestId",
                table: "TemperatureRiseTests",
                column: "TransformerTestId");

            migrationBuilder.CreateIndex(
                name: "IX_VoltageRatioTests_TransformerTestId",
                table: "VoltageRatioTests",
                column: "TransformerTestId");

            migrationBuilder.CreateIndex(
                name: "IX_WindingResistanceTests_TransformerTestId",
                table: "WindingResistanceTests",
                column: "TransformerTestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DesignDataEntities");

            migrationBuilder.DropTable(
                name: "HighVoltageTests");

            migrationBuilder.DropTable(
                name: "InducedOverVoltageTests");

            migrationBuilder.DropTable(
                name: "InstrumentSettings");

            migrationBuilder.DropTable(
                name: "InsulationTests");

            migrationBuilder.DropTable(
                name: "LoadLossTests");

            migrationBuilder.DropTable(
                name: "LotTransformers");

            migrationBuilder.DropTable(
                name: "NoLoadLossTests");

            migrationBuilder.DropTable(
                name: "ReportHeaders");

            migrationBuilder.DropTable(
                name: "ResistanceMeasurementReadings");

            migrationBuilder.DropTable(
                name: "TemperatureDeterminationReadings");

            migrationBuilder.DropTable(
                name: "TemperatureRiseTestReadings");

            migrationBuilder.DropTable(
                name: "TrippingSettings");

            migrationBuilder.DropTable(
                name: "VoltageRatioTests");

            migrationBuilder.DropTable(
                name: "WindingResistanceTests");

            migrationBuilder.DropTable(
                name: "Lots");

            migrationBuilder.DropTable(
                name: "ResistanceMeasurements");

            migrationBuilder.DropTable(
                name: "TemperatureDeterminations");

            migrationBuilder.DropTable(
                name: "TemperatureRiseTests");

            migrationBuilder.DropColumn(
                name: "ConfirmPassword",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Designation",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SecurityAnswer",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SecurityQuestion",
                table: "Users");

            migrationBuilder.AlterColumn<string>(
                name: "WindingVariation",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "WindingSecondary",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "WindingPrimary",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "WindingMaterial",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Winding",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Vector",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "TimeVoltageTest",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TemplateName",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TapProvided",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TapChanger",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StarRating",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "SecondaryTwo",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "SecondaryThree",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "SecondaryOne",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "SecondaryFour",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Root",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReviewedBy",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceStandard",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "RefTemprature",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "PrimaryTwo",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "PrimaryThree",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "PrimaryOne",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "PrimaryFour",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PTRatioLoadLoss",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PTRatioIOVT",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PTRatio",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "NoLoadLoass",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "NoLoadCurrent",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LV_Unit",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LV_TestCurrent",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "LV_1W",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "LV_1V",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "LV_1U",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "InsulationTime",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HV_Unit",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HV_TestCurrent",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "HV_AcceptanceLimit",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "HV_1W",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "HV_1V",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "HV_1U",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cooling",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Conditions",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "CTRatioLoadLoss",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CTRatioIOVT",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CTRatio",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AcceptanceTolerence",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AcceptanceCriteriavoltageRatio",
                table: "TransformerTests",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransformerName",
                table: "TransformerTests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
