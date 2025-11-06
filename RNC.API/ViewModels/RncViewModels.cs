using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using RNC.API.Models;

namespace RNC.API.ViewModels;

public class RncListItemViewModel
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class RncDetailViewModel
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public RncStatus StatusValue { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string? Resolution { get; set; }
    public string? RootCause { get; set; }
    public List<RncCommentViewModel> Comments { get; set; } = new();
}

public class RncDetailPageViewModel
{
    public RncDetailViewModel Rnc { get; set; } = new();
    public AddCommentViewModel Comment { get; set; } = new();
    public UpdateStatusViewModel StatusUpdate { get; set; } = new();
    public IEnumerable<SelectListItem> StatusOptions { get; set; } = new List<SelectListItem>();
}

public class CreateRncViewModel
{
    [Required]
    [Display(Name = "Título")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Descrição")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Categoria")]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [Display(Name = "Prioridade")]
    [Range(1, 4)]
    public int Priority { get; set; } = 2;

    [Display(Name = "Data de Vencimento")]
    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }
}

public class AddCommentViewModel
{
    public int RncId { get; set; }

    [Required]
    [Display(Name = "Comentário")]
    public string Content { get; set; } = string.Empty;
}

public class RncCommentViewModel
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UpdateStatusViewModel
{
    public int RncId { get; set; }

    [Display(Name = "Status")]
    public RncStatus Status { get; set; }
}

public class PrioritySummaryViewModel
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public int Priority { get; set; }
}

public class StatusSummaryViewModel
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public RncStatus Status { get; set; }
}

public class PaginationViewModel
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }

    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
}

public class RncDashboardViewModel
{
    public IReadOnlyList<RncListItemViewModel> Items { get; set; } = new List<RncListItemViewModel>();
    public PaginationViewModel Pagination { get; set; } = new();
    public IReadOnlyList<PrioritySummaryViewModel> PrioritySummary { get; set; } = new List<PrioritySummaryViewModel>();
    public IReadOnlyList<StatusSummaryViewModel> StatusSummary { get; set; } = new List<StatusSummaryViewModel>();
}
