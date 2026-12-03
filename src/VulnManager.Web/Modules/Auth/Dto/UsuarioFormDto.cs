using System.ComponentModel.DataAnnotations;

namespace VulnManager.Web.Modules.Auth.Dto;

public class UsuarioFormDto
{
    public int IdUsuario { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [MaxLength(100)]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [MaxLength(150)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string? Senha { get; set; }

    [Required(ErrorMessage = "Selecione um perfil.")]
    [Display(Name = "Perfil de Acesso")]
    public int IdPerfil { get; set; }

    [Display(Name = "Usuário Ativo")]
    public bool Ativo { get; set; } = true;
}
