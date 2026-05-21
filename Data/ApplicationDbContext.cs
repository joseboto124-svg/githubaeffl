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
            new Especialidade { Id = 1, Nome = "Ortodontia",       Descricao = "Correcção de dentes e maxilares mal posicionados" },
            new Especialidade { Id = 2, Nome = "Implantologia",    Descricao = "Implantes dentários e reabilitação oral" },
            new Especialidade { Id = 3, Nome = "Endodontia",       Descricao = "Tratamento de canal radicular" },
            new Especialidade { Id = 4, Nome = "Periodontologia",  Descricao = "Tratamento de gengiva e estruturas de suporte" },
            new Especialidade { Id = 5, Nome = "Odontopediatria",  Descricao = "Medicina dentária infantil" }
        );

        builder.Entity<Dentista>().HasData(
            new Dentista { Id = 1, Nome = "Dr. Carlos Silva",  CedulaProfissional = "OMD-12345", Telefone = "912 111 222", Email = "carlos@clinica.pt",  EspecialidadeId = 1 },
            new Dentista { Id = 2, Nome = "Dra. Ana Sousa",    CedulaProfissional = "OMD-54321", Telefone = "912 333 444", Email = "ana@clinica.pt",     EspecialidadeId = 2 },
            new Dentista { Id = 3, Nome = "Dr. Paulo Lima",    CedulaProfissional = "OMD-99887", Telefone = "912 555 666", Email = "paulo@clinica.pt",   EspecialidadeId = 3 }
        );

        builder.Entity<Paciente>().HasData(
            new Paciente { Id = 1, Nome = "João Pereira",   NumeroUtente = "100000001", Telefone = "961 111 222", Email = "joao@email.pt",  DataNascimento = new DateTime(1985, 3, 15), Morada = "Rua das Flores, 10, Lisboa" },
            new Paciente { Id = 2, Nome = "Maria Oliveira", NumeroUtente = "100000002", Telefone = "961 333 444", Email = "maria@email.pt", DataNascimento = new DateTime(1992, 7, 22), Morada = "Av. da Liberdade, 50, Porto" }
        );

        builder.Entity<Consulta>().HasData(
            new Consulta { Id = 1, DataHora = new DateTime(2026, 6, 1, 9, 0, 0),   Status = StatusConsulta.Agendada,  PacienteId = 1, DentistaId = 1, Observacoes = "Consulta de avaliação ortodôntica" },
            new Consulta { Id = 2, DataHora = new DateTime(2026, 6, 2, 14, 30, 0), Status = StatusConsulta.Agendada,  PacienteId = 2, DentistaId = 2, Observacoes = "Avaliação para implante" }
        );
    }
}
