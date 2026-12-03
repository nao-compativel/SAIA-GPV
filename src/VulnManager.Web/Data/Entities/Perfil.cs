using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VulnManager.Web.Data.Entities;

[Table("perfis")]
public class Perfil
{
    [Key]
    [Column("id_perfil")]
    public int IdPerfil { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(255)]
    [Column("descricao")]
    public string? Descricao { get; set; }

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
