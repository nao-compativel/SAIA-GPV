using System.ComponentModel.DataAnnotations;
using VulnManager.Web.Data.Entities;

namespace VulnManager.Web.Modules.Assets.Dto;

public class AtivoFormDto
{
    public int IdAtivo { get; set; }

    [Required(ErrorMessage = "Informe o nome do ativo (hostname ou identificador).")]
    [MaxLength(100)]
    [Display(Name = "Nome do Ativo")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o tipo do ativo.")]
    [MaxLength(50)]
    [Display(Name = "Tipo")]
    public string Tipo { get; set; } = "Servidor";

    [MaxLength(100)]
    [Display(Name = "Sistema Operacional")]
    public string? SistemaOperacional { get; set; }

    [MaxLength(45)]
    [Display(Name = "Endereço IP")]
    public string? EnderecoIp { get; set; }

    [MaxLength(100)]
    [Display(Name = "Fabricante")]
    public string? Fabricante { get; set; }

    [MaxLength(100)]
    [Display(Name = "Modelo")]
    public string? Modelo { get; set; }

    [Required]
    [Display(Name = "Criticidade")]
    public CriticidadeAtivo Criticidade { get; set; } = CriticidadeAtivo.MEDIA;

    [Required]
    [Display(Name = "Nível de Exposição")]
    public NivelExposicaoAtivo NivelExposicao { get; set; } = NivelExposicaoAtivo.INTERNO;

    [MaxLength(150)]
    [Display(Name = "Serviço Associado")]
    public string? Servico { get; set; }

    [Display(Name = "Responsável")]
    public int? ResponsavelId { get; set; }

    [Display(Name = "Ativo em Operação")]
    public bool AtivoStatus { get; set; } = true;
}
