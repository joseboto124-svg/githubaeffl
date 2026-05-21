using System.ComponentModel.DataAnnotations;

namespace ClinicaDentistas.Models;

public class UsuarioViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
}

public class CriarUsuarioViewModel
{
    [Display(Name = "E-mail (para staff)")]
    [EmailAddress]
    public string? Email { get; set; }

    [Display(Name = "Nº de Utente (para pacientes)")]
    public string? NumeroUtente { get; set; }

    [Required(ErrorMessage = "Senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Perfil é obrigatório")]
    [Display(Name = "Perfil de acesso")]
    public string Role { get; set; } = string.Empty;

    public List<string> RolesDisponiveis { get; set; } = new();
}

public class EditarUsuarioViewModel
{
    public string Id { get; set; } = string.Empty;

    [Display(Name = "Login")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Perfil é obrigatório")]
    [Display(Name = "Perfil de acesso")]
    public string Role { get; set; } = string.Empty;

    public List<string> RolesDisponiveis { get; set; } = new();
}

public class ResetSenhaViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nova senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres")]
    [DataType(DataType.Password)]
    [Display(Name = "Nova senha")]
    public string NovaSenha { get; set; } = string.Empty;
}
