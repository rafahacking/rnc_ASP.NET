namespace RNC.API.Models;

/// <summary>
/// Modelo principal de Reclamação/Não-Conformidade
/// </summary>
public class Rnc
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public RncStatus Status { get; set; } = RncStatus.Aberta;
    public int Priority { get; set; } = 1; // 1 = Baixa, 2 = Média, 3 = Alta, 4 = Crítica
    
    // Relacionamentos
    public int CreatedByUserId { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }
    
    public int? AssignedToUserId { get; set; }
    public ApplicationUser? AssignedToUser { get; set; }
    
    // Datas
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ClosedAt { get; set; }
    
    // Observações
    public string? Resolution { get; set; }
    public string? RootCause { get; set; }
    
    // Rastreamento
    public ICollection<RncComment> Comments { get; set; } = new List<RncComment>();
    public ICollection<RncAttachment> Attachments { get; set; } = new List<RncAttachment>();
}
