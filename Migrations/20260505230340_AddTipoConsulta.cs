using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetManagerAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddTipoConsulta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TipoConsulta",
                table: "Consultas",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TipoConsulta",
                table: "Consultas");
        }
    }
}
