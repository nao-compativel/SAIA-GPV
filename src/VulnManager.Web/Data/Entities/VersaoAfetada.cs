using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

[Table("versoes_afetadas")]
public class VersaoAfetada
{
    [Key]
    [Column("id_versao")]
    public int IdVersao { get; set; }

    [Column("id_vulnerabilidade")]
    public int IdVulnerabilidade { get; set; }

    [MaxLength(100)]
    [Column("fabricante")]
    public string? Fabricante { get; set; }

    [MaxLength(150)]
    [Column("produto")]
    public string? Produto { get; set; }

    [MaxLength(100)]
    [Column("versao")]
    public string? Versao { get; set; }

    [MaxLength(100)]
    [Column("versao_inicial")]
    public string? VersaoInicial { get; set; }

    [MaxLength(100)]
    [Column("versao_final")]
    public string? VersaoFinal { get; set; }

    [ForeignKey(nameof(IdVulnerabilidade))]
    public Vulnerabilidade Vulnerabilidade { get; set; } = null!;
}
