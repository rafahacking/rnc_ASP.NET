using Microsoft.AspNetCore.Identity;

namespace RNC.API.Models;

/// <summary>
/// Usuário da aplicação integrado ao ASP.NET Core Identity.
/// </summary>
public class ApplicationUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Relacionamentos
    public ICollection<Rnc> RncsCreated { get; set; } = new List<Rnc>();
    public ICollection<Rnc> RncsAssigned { get; set; } = new List<Rnc>();
}
