using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

public enum StatusAtivoVulnerabilidade
{
    ABERTA,
    EM_ANALISE,
    EM_CORRECAO,
    MITIGADA,
    CORRIGIDA,
    FALSO_POSITIVO
}

[Table("ativo_vulnerabilidades")]
public class AtivoVulnerabilidade
{
    [Key]
    [Column("id_registro")]
    public int IdRegistro { get; set; }

    [Column("id_ativo")]
    public int IdAtivo { get; set; }

    [Column("id_vulnerabilidade")]
    public int IdVulnerabilidade { get; set; }

    [Column("data_identificacao")]
    public DateTime DataIdentificacao { get; set; } = DateTime.UtcNow;

    [Column("status")]
    public StatusAtivoVulnerabilidade Status { get; set; } = StatusAtivoVulnerabilidade.ABERTA;

    [Column("observacao")]
    public string? Observacao { get; set; }

    [ForeignKey(nameof(IdAtivo))]
    public Ativo Ativo { get; set; } = null!;

    [ForeignKey(nameof(IdVulnerabilidade))]
    public Vulnerabilidade Vulnerabilidade { get; set; } = null!;

    public ICollection<Priorizacao> Priorizacoes { get; set; } = new List<Priorizacao>();
    public ICollection<RecomendacaoIa> RecomendacoesIa { get; set; } = new List<RecomendacaoIa>();
    public ICollection<Tratamento> Tratamentos { get; set; } = new List<Tratamento>();
}
