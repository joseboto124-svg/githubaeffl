using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicaDentistas.Data.Migrations
{
    /// <inheritdoc />
    public partial class TraducaoPT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cpf",
                table: "Pacientes");

            migrationBuilder.RenameColumn(
                name: "Endereco",
                table: "Pacientes",
                newName: "Morada");

            migrationBuilder.RenameColumn(
                name: "Cro",
                table: "Dentistas",
                newName: "CedulaProfissional");

            migrationBuilder.AddColumn<string>(
                name: "NumeroUtente",
                table: "Pacientes",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Dentistas",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CedulaProfissional", "Email", "Telefone" },
                values: new object[] { "OMD-12345", "carlos@clinica.pt", "912 111 222" });

            migrationBuilder.UpdateData(
                table: "Dentistas",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CedulaProfissional", "Email", "Nome", "Telefone" },
                values: new object[] { "OMD-54321", "ana@clinica.pt", "Dra. Ana Sousa", "912 333 444" });

            migrationBuilder.UpdateData(
                table: "Dentistas",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CedulaProfissional", "Email", "Telefone" },
                values: new object[] { "OMD-99887", "paulo@clinica.pt", "912 555 666" });

            migrationBuilder.UpdateData(
                table: "Especialidades",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descricao",
                value: "Correcção de dentes e maxilares mal posicionados");

            migrationBuilder.UpdateData(
                table: "Especialidades",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nome",
                value: "Implantologia");

            migrationBuilder.UpdateData(
                table: "Especialidades",
                keyColumn: "Id",
                keyValue: 4,
                column: "Nome",
                value: "Periodontologia");

            migrationBuilder.UpdateData(
                table: "Especialidades",
                keyColumn: "Id",
                keyValue: 5,
                column: "Descricao",
                value: "Medicina dentária infantil");

            migrationBuilder.UpdateData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "Morada", "NumeroUtente", "Telefone" },
                values: new object[] { "joao@email.pt", "Rua das Flores, 10, Lisboa", "100000001", "961 111 222" });

            migrationBuilder.UpdateData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "Morada", "NumeroUtente", "Telefone" },
                values: new object[] { "maria@email.pt", "Av. da Liberdade, 50, Porto", "100000002", "961 333 444" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumeroUtente",
                table: "Pacientes");

            migrationBuilder.RenameColumn(
                name: "Morada",
                table: "Pacientes",
                newName: "Endereco");

            migrationBuilder.RenameColumn(
                name: "CedulaProfissional",
                table: "Dentistas",
                newName: "Cro");

            migrationBuilder.AddColumn<string>(
                name: "Cpf",
                table: "Pacientes",
                type: "TEXT",
                maxLength: 14,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Dentistas",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cro", "Email", "Telefone" },
                values: new object[] { "CRO-SP 12345", "carlos@clinica.com", "(11) 9999-1111" });

            migrationBuilder.UpdateData(
                table: "Dentistas",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cro", "Email", "Nome", "Telefone" },
                values: new object[] { "CRO-SP 54321", "ana@clinica.com", "Dra. Ana Souza", "(11) 9999-2222" });

            migrationBuilder.UpdateData(
                table: "Dentistas",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cro", "Email", "Telefone" },
                values: new object[] { "CRO-SP 99887", "paulo@clinica.com", "(11) 9999-3333" });

            migrationBuilder.UpdateData(
                table: "Especialidades",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descricao",
                value: "Correção de dentes e maxilares mal posicionados");

            migrationBuilder.UpdateData(
                table: "Especialidades",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nome",
                value: "Implantodontia");

            migrationBuilder.UpdateData(
                table: "Especialidades",
                keyColumn: "Id",
                keyValue: 4,
                column: "Nome",
                value: "Periodontia");

            migrationBuilder.UpdateData(
                table: "Especialidades",
                keyColumn: "Id",
                keyValue: 5,
                column: "Descricao",
                value: "Odontologia infantil");

            migrationBuilder.UpdateData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cpf", "Email", "Endereco", "Telefone" },
                values: new object[] { "123.456.789-00", "joao@email.com", null, "(11) 8888-1111" });

            migrationBuilder.UpdateData(
                table: "Pacientes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cpf", "Email", "Endereco", "Telefone" },
                values: new object[] { "987.654.321-00", "maria@email.com", null, "(11) 8888-2222" });
        }
    }
}
