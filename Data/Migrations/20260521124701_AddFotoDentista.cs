using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicaDentistas.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFotoDentista : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Foto",
                table: "Dentistas",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Dentistas",
                keyColumn: "Id",
                keyValue: 1,
                column: "Foto",
                value: null);

            migrationBuilder.UpdateData(
                table: "Dentistas",
                keyColumn: "Id",
                keyValue: 2,
                column: "Foto",
                value: null);

            migrationBuilder.UpdateData(
                table: "Dentistas",
                keyColumn: "Id",
                keyValue: 3,
                column: "Foto",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Foto",
                table: "Dentistas");
        }
    }
}
