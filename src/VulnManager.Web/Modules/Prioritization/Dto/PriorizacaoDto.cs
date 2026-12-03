using VulnManager.Web.Data.Entities;

namespace VulnManager.Web.Modules.Prioritization.Dto;

/// <summary>
/// DTO base preparado na Semana 01 para o módulo de Priorização Contextualizada de Vulnerabilidades.
/// </summary>
public class PriorizacaoDto
{
    public int IdRegistro { get; set; }
    public decimal PontuacaoRisco { get; set; }
    public NivelRisco NivelRisco { get; set; }
    public string? Justificativa { get; set; }
}
