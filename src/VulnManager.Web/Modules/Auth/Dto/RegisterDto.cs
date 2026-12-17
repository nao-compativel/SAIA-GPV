using System.ComponentModel.DataAnnotations;

namespace VulnManager.Web.Modules.Auth.Dto;

public class RegisterDto
{
    [Required(ErrorMessage = "Informe o nome completo.")]
    [MaxLength(100)]
    [Display(Name = "Nome Completo")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [MaxLength(150)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme a senha.")]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não coincidem.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar Senha")]
    public string ConfirmarSenha { get; set; } = string.Empty;

    [Range(typeof(bool), "true", "true", ErrorMessage = "Você precisa ler e aceitar o Termo de Uso e Consentimento para se cadastrar.")]
    [Display(Name = "Li e aceito o Termo de Uso e Consentimento (LGPD)")]
    public bool AceitoTermos { get; set; }
}
