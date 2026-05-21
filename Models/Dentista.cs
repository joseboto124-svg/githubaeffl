using System.ComponentModel.DataAnnotations;

namespace ClinicaDentistas.Models;

public class Dentista
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "CRO é obrigatório")]
    [StringLength(20)]
    [Display(Name = "CRO")]
    public string Cro { get; set; } = string.Empty;

    [Phone]
    [Display(Name = "Telefone")]
    public string? Telefone { get; set; }

    [EmailAddress]
    [Display(Name = "E-mail")]
    public string? Email { get; set; }

    [Display(Name = "Especialidade")]
    public int EspecialidadeId { get; set; }
    public Especialidade? Especialidade { get; set; }

    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
}
