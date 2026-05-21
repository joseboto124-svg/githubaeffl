using System.ComponentModel.DataAnnotations;

namespace ClinicaDentistas.Models;

public class UsuarioViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class CriarUsuarioViewModel
{
    [Required(ErrorMessage = "E-mail é obrigatório")]
    [EmailAddress]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role é obrigatório")]
    [Display(Name = "Perfil de acesso")]
    public string Role { get; set; } = string.Empty;

    public List<string> RolesDisponiveis { get; set; } = new();
}

public class EditarUsuarioViewModel
{
    public string Id { get; set; } = string.Empty;

    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role é obrigatório")]
    [Display(Name = "Perfil de acesso")]
    public string Role { get; set; } = string.Empty;

    public List<string> RolesDisponiveis { get; set; } = new();
}
