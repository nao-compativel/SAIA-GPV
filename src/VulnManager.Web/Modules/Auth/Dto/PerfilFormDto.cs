using System.ComponentModel.DataAnnotations;

namespace VulnManager.Web.Modules.Auth.Dto;

public class PerfilFormDto
{
    public int IdPerfil { get; set; }

    [Required(ErrorMessage = "Informe o nome do perfil.")]
    [MaxLength(50)]
    [Display(Name = "Nome do Perfil")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(255)]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }
}
