using System.ComponentModel.DataAnnotations;

namespace ClinicaDentistas.Models;

public enum StatusConsulta
{
    Agendada,
    Confirmada,
    Realizada,
    Cancelada
}

public class Consulta
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Data é obrigatória")]
    [Display(Name = "Data e Hora")]
    [DataType(DataType.DateTime)]
    public DateTime DataHora { get; set; }

    [Display(Name = "Status")]
    public StatusConsulta Status { get; set; } = StatusConsulta.Agendada;

    [StringLength(500)]
    [Display(Name = "Observações")]
    public string? Observacoes { get; set; }

    [Required]
    [Display(Name = "Paciente")]
    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }

    [Required]
    [Display(Name = "Dentista")]
    public int DentistaId { get; set; }
    public Dentista? Dentista { get; set; }
}
