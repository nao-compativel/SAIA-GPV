using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

public enum CriticidadeAtivo
{
    BAIXA,
    MEDIA,
    ALTA,
    CRITICA
}

public enum NivelExposicaoAtivo
{
    INTERNO,
    DMZ,
    INTERNET
}

[Table("ativos")]
public class Ativo
{
    [Key]
    [Column("id_ativo")]
    public int IdAtivo { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("sistema_operacional")]
    public string? SistemaOperacional { get; set; }

    [MaxLength(45)]
    [Column("endereco_ip")]
    public string? EnderecoIp { get; set; }

    [MaxLength(100)]
    [Column("fabricante")]
    public string? Fabricante { get; set; }

    [MaxLength(100)]
    [Column("modelo")]
    public string? Modelo { get; set; }

    [Required]
    [Column("criticidade")]
    public CriticidadeAtivo Criticidade { get; set; } = CriticidadeAtivo.MEDIA;

    [Required]
    [Column("nivel_exposicao")]
    public NivelExposicaoAtivo NivelExposicao { get; set; } = NivelExposicaoAtivo.INTERNO;

    [MaxLength(150)]
    [Column("servico")]
    public string? Servico { get; set; }

    [Column("responsavel")]
    public int? ResponsavelId { get; set; }

    [Column("data_cadastro")]
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    [Column("ativo")]
    public bool AtivoStatus { get; set; } = true;

    [ForeignKey(nameof(ResponsavelId))]
    public Usuario? Responsavel { get; set; }

    public ICollection<AtivoVulnerabilidade> AtivoVulnerabilidades { get; set; } = new List<AtivoVulnerabilidade>();
}
