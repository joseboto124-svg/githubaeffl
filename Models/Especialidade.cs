using System.ComponentModel.DataAnnotations;

namespace ClinicaDentistas.Models;

public class Especialidade
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(100)]
    [Display(Name = "Especialidade")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    public ICollection<Dentista> Dentistas { get; set; } = new List<Dentista>();
}
