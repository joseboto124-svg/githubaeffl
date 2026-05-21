using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicaDentistas.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Especialidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pacientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Cpf = table.Column<string>(type: "TEXT", maxLength: 14, nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Telefone = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    Endereco = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pacientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dentistas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Cro = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Telefone = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    EspecialidadeId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dentistas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dentistas_Especialidades_EspecialidadeId",
                        column: x => x.EspecialidadeId,
                        principalTable: "Especialidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Consultas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataHora = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Observacoes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    PacienteId = table.Column<int>(type: "INTEGER", nullable: false),
                    DentistaId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consultas_Dentistas_DentistaId",
                        column: x => x.DentistaId,
                        principalTable: "Dentistas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Consultas_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Especialidades",
                columns: new[] { "Id", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, "Correção de dentes e maxilares mal posicionados", "Ortodontia" },
                    { 2, "Implantes dentários e reabilitação oral", "Implantodontia" },
                    { 3, "Tratamento de canal radicular", "Endodontia" },
                    { 4, "Tratamento de gengiva e estruturas de suporte", "Periodontia" },
                    { 5, "Odontologia infantil", "Odontopediatria" }
                });

            migrationBuilder.InsertData(
                table: "Pacientes",
                columns: new[] { "Id", "Cpf", "DataNascimento", "Email", "Endereco", "Nome", "Telefone" },
                values: new object[,]
                {
                    { 1, "123.456.789-00", new DateTime(1985, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "joao@email.com", null, "João Pereira", "(11) 8888-1111" },
                    { 2, "987.654.321-00", new DateTime(1992, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "maria@email.com", null, "Maria Oliveira", "(11) 8888-2222" }
                });

            migrationBuilder.InsertData(
                table: "Dentistas",
                columns: new[] { "Id", "Cro", "Email", "EspecialidadeId", "Nome", "Telefone" },
                values: new object[,]
                {
                    { 1, "CRO-SP 12345", "carlos@clinica.com", 1, "Dr. Carlos Silva", "(11) 9999-1111" },
                    { 2, "CRO-SP 54321", "ana@clinica.com", 2, "Dra. Ana Souza", "(11) 9999-2222" },
                    { 3, "CRO-SP 99887", "paulo@clinica.com", 3, "Dr. Paulo Lima", "(11) 9999-3333" }
                });

            migrationBuilder.InsertData(
                table: "Consultas",
                columns: new[] { "Id", "DataHora", "DentistaId", "Observacoes", "PacienteId", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, "Consulta de avaliação ortodôntica", 1, 0 },
                    { 2, new DateTime(2026, 6, 2, 14, 30, 0, 0, DateTimeKind.Unspecified), 2, "Avaliação para implante", 2, 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_DentistaId",
                table: "Consultas",
                column: "DentistaId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_PacienteId",
                table: "Consultas",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Dentistas_EspecialidadeId",
                table: "Dentistas",
                column: "EspecialidadeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consultas");

            migrationBuilder.DropTable(
                name: "Dentistas");

            migrationBuilder.DropTable(
                name: "Pacientes");

            migrationBuilder.DropTable(
                name: "Especialidades");
        }
    }
}
