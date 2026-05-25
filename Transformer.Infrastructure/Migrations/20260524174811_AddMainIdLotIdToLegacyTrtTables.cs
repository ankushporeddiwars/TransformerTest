using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMainIdLotIdToLegacyTrtTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "trtest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "trtest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "trt_UploadImage",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "trt_UploadImage",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "Trt_image",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "Trt_image",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "trt_dgv_header",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "trt_dgv_header",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "trt_details_for_Report",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "trt_details_for_Report",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "trt_details_det",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "trt_details_det",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "trt_detail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "trt_detail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "trt_cool_curve",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "trt_cool_curve",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "temp_trt_header",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "temp_trt_header",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "temp_trt_detail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "temp_trt_detail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "temp_trt_det",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "temp_trt_det",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "shrt_trt_header",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "shrt_trt_header",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "shrt_trt_detail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MainId",
                table: "shrt_trt_detail",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LotId",
                table: "trtest");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "trtest");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "trt_UploadImage");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "trt_UploadImage");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "Trt_image");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "Trt_image");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "trt_dgv_header");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "trt_dgv_header");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "trt_details_for_Report");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "trt_details_for_Report");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "trt_details_det");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "trt_details_det");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "trt_detail");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "trt_detail");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "trt_cool_curve");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "trt_cool_curve");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "temp_trt_header");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "temp_trt_header");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "temp_trt_detail");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "temp_trt_detail");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "temp_trt_det");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "temp_trt_det");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "shrt_trt_header");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "shrt_trt_header");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "shrt_trt_detail");

            migrationBuilder.DropColumn(
                name: "MainId",
                table: "shrt_trt_detail");
        }
    }
}
