using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

[Table("usuarios")]
public class Usuario
{
    [Key]
    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [Column("senha")]
    public string Senha { get; set; } = string.Empty;

    [Column("id_perfil")]
    public int IdPerfil { get; set; }

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    [Column("data_cadastro")]
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(IdPerfil))]
    public Perfil Perfil { get; set; } = null!;

    public ICollection<Ativo> AtivosResponsaveis { get; set; } = new List<Ativo>();
    public ICollection<HistoricoAlteracao> HistoricoAlteracoes { get; set; } = new List<HistoricoAlteracao>();
    public ICollection<Priorizacao> Priorizacoes { get; set; } = new List<Priorizacao>();
    public ICollection<Tratamento> Tratamentos { get; set; } = new List<Tratamento>();
}
