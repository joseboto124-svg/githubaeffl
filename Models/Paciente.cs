using System.ComponentModel.DataAnnotations;

namespace ClinicaDentistas.Models;

public class Paciente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Número de Utente é obrigatório")]
    [StringLength(20)]
    [Display(Name = "Nº de Utente")]
    public string NumeroUtente { get; set; } = string.Empty;

    [Display(Name = "Data de Nascimento")]
    [DataType(DataType.Date)]
    public DateTime? DataNascimento { get; set; }

    [Phone]
    [Display(Name = "Telefone")]
    public string? Telefone { get; set; }

    [EmailAddress]
    [Display(Name = "E-mail")]
    public string? Email { get; set; }

    [StringLength(300)]
    [Display(Name = "Morada")]
    public string? Morada { get; set; }

    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
}
