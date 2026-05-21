using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Especialidade> Especialidades { get; set; }
    public DbSet<Dentista> Dentistas { get; set; }
    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<Consulta> Consultas { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Especialidade>().HasData(
            new Especialidade { Id = 1, Nome = "Ortodontia", Descricao = "Correção de dentes e maxilares mal posicionados" },
            new Especialidade { Id = 2, Nome = "Implantodontia", Descricao = "Implantes dentários e reabilitação oral" },
            new Especialidade { Id = 3, Nome = "Endodontia", Descricao = "Tratamento de canal radicular" },
            new Especialidade { Id = 4, Nome = "Periodontia", Descricao = "Tratamento de gengiva e estruturas de suporte" },
            new Especialidade { Id = 5, Nome = "Odontopediatria", Descricao = "Odontologia infantil" }
        );

        builder.Entity<Dentista>().HasData(
            new Dentista { Id = 1, Nome = "Dr. Carlos Silva", Cro = "CRO-SP 12345", Telefone = "(11) 9999-1111", Email = "carlos@clinica.com", EspecialidadeId = 1 },
            new Dentista { Id = 2, Nome = "Dra. Ana Souza", Cro = "CRO-SP 54321", Telefone = "(11) 9999-2222", Email = "ana@clinica.com", EspecialidadeId = 2 },
            new Dentista { Id = 3, Nome = "Dr. Paulo Lima", Cro = "CRO-SP 99887", Telefone = "(11) 9999-3333", Email = "paulo@clinica.com", EspecialidadeId = 3 }
        );

        builder.Entity<Paciente>().HasData(
            new Paciente { Id = 1, Nome = "João Pereira", Cpf = "123.456.789-00", Telefone = "(11) 8888-1111", Email = "joao@email.com", DataNascimento = new DateTime(1985, 3, 15) },
            new Paciente { Id = 2, Nome = "Maria Oliveira", Cpf = "987.654.321-00", Telefone = "(11) 8888-2222", Email = "maria@email.com", DataNascimento = new DateTime(1992, 7, 22) }
        );

        builder.Entity<Consulta>().HasData(
            new Consulta { Id = 1, DataHora = new DateTime(2026, 6, 1, 9, 0, 0), Status = StatusConsulta.Agendada, PacienteId = 1, DentistaId = 1, Observacoes = "Consulta de avaliação ortodôntica" },
            new Consulta { Id = 2, DataHora = new DateTime(2026, 6, 2, 14, 30, 0), Status = StatusConsulta.Agendada, PacienteId = 2, DentistaId = 2, Observacoes = "Avaliação para implante" }
        );
    }
}
