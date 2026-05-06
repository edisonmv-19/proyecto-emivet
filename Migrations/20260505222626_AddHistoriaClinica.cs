using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VetManagerAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddHistoriaClinica : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Consultas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MascotaId = table.Column<int>(type: "integer", nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    FechaConsulta = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    MotivoConsulta = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    EnfermedadActual = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Alimentacion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Vacunacion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Desparasitacion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    AntecedentesPatologicos = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    AntecedentesCirugias = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Temperatura = table.Column<decimal>(type: "numeric", nullable: true),
                    FrecuenciaCardiaca = table.Column<int>(type: "integer", nullable: true),
                    FrecuenciaRespiratoria = table.Column<int>(type: "integer", nullable: true),
                    PesoConsulta = table.Column<decimal>(type: "numeric", nullable: true),
                    TiempoLlenadoCapilar = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ColorMucosas = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    EstadoHidratacion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CondicionCorporal = table.Column<int>(type: "integer", nullable: true),
                    ExamenFisicoObservaciones = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    DiagnosticoPresuntivo = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DiagnosticoDefinitivo = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Tratamiento = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Medicamentos = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Observaciones = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ProximaCita = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consultas_Mascotas_MascotaId",
                        column: x => x.MascotaId,
                        principalTable: "Mascotas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Consultas_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Archivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MascotaId = table.Column<int>(type: "integer", nullable: false),
                    ConsultaId = table.Column<int>(type: "integer", nullable: true),
                    NombreOriginal = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    NombreAlmacenado = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TamanioBytes = table.Column<long>(type: "bigint", nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FechaSubida = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Archivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Archivos_Consultas_ConsultaId",
                        column: x => x.ConsultaId,
                        principalTable: "Consultas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Archivos_Mascotas_MascotaId",
                        column: x => x.MascotaId,
                        principalTable: "Mascotas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Archivos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Archivos_ConsultaId",
                table: "Archivos",
                column: "ConsultaId");

            migrationBuilder.CreateIndex(
                name: "IX_Archivos_MascotaId",
                table: "Archivos",
                column: "MascotaId");

            migrationBuilder.CreateIndex(
                name: "IX_Archivos_UsuarioId",
                table: "Archivos",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_MascotaId",
                table: "Consultas",
                column: "MascotaId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_UsuarioId",
                table: "Consultas",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Archivos");

            migrationBuilder.DropTable(
                name: "Consultas");
        }
    }
}
