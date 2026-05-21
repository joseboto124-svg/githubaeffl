using System.ComponentModel.DataAnnotations;

namespace ClinicaDentistas.Models;

public class NovaConsultaViewModel
{
    [Required(ErrorMessage = "Seleccione um dentista")]
    [Display(Name = "Dentista")]
    public int DentistaId { get; set; }

    [Required(ErrorMessage = "Indique a data e hora")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Data e Hora")]
    public DateTime DataHora { get; set; }

    [StringLength(500)]
    [Display(Name = "Observações / Motivo")]
    public string? Observacoes { get; set; }

    public int? EspecialidadeId { get; set; }
}
