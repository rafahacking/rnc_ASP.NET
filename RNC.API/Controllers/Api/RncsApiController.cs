using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RNC.API.Data;
using RNC.API.Models;
using System.Text.RegularExpressions;

namespace RNC.API.Controllers.Api;

[Authorize]
[ApiController]
[Route("api/rncs")]
public class RncsApiController : ControllerBase
{
    private readonly RncDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public RncsApiController(RncDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = _context.Rncs
            .Include(r => r.CreatedByUser)
            .Include(r => r.AssignedToUser)
            .OrderByDescending(r => r.CreatedAt);

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new
            {
                r.Id,
                r.Number,
                r.Title,
                r.Description,
                r.Category,
                Status = (int)r.Status,
                StatusDisplay = r.Status.ToString(),
                r.Priority,
                PriorityDisplay = r.Priority == 1 ? "Baixa" : r.Priority == 2 ? "Média" : r.Priority == 3 ? "Alta" : "Crítica",
                r.CreatedAt,
                r.UpdatedAt,
                r.DueDate,
                r.ClosedAt,
                CreatedByUserName = r.CreatedByUser!.FullName,
                AssignedToUserName = r.AssignedToUser != null ? r.AssignedToUser.FullName : null
            })
            .ToListAsync();

        return Ok(new
        {
            items,
            page,
            pageSize,
            totalPages,
            totalItems
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var rnc = await _context.Rncs
            .Include(r => r.CreatedByUser)
            .Include(r => r.AssignedToUser)
            .Include(r => r.Comments).ThenInclude(c => c.User)
            .Include(r => r.Attachments)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rnc == null)
            return NotFound();

        return Ok(new
        {
            rnc.Id,
            rnc.Number,
            rnc.Title,
            rnc.Description,
            rnc.Category,
            Status = (int)rnc.Status,
            StatusDisplay = rnc.Status.ToString(),
            rnc.Priority,
            PriorityDisplay = rnc.Priority == 1 ? "Baixa" : rnc.Priority == 2 ? "Média" : rnc.Priority == 3 ? "Alta" : "Crítica",
            rnc.CreatedAt,
            rnc.UpdatedAt,
            rnc.DueDate,
            rnc.ClosedAt,
            rnc.Resolution,
            rnc.RootCause,
            CreatedByUser = new { rnc.CreatedByUser!.FullName, rnc.CreatedByUser.Department },
            AssignedToUser = rnc.AssignedToUser != null ? new { rnc.AssignedToUser.FullName, rnc.AssignedToUser.Department } : null,
            Comments = rnc.Comments.Select(c => new
            {
                c.Id,
                c.Content,
                c.CreatedAt,
                UserName = c.User!.FullName
            }),
            Attachments = rnc.Attachments.Select(a => new
            {
                a.Id,
                a.FileName,
                a.FileType,
                a.FileSize,
                a.CreatedAt
            })
        });
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var rncs = await _context.Rncs
            .Include(r => r.CreatedByUser)
            .Include(r => r.AssignedToUser)
            .ToListAsync();

        var statusSummary = new
        {
            aberta = rncs.Count(r => r.Status == RncStatus.Aberta),
            emAndamento = rncs.Count(r => r.Status == RncStatus.EmAndamento),
            resolvida = rncs.Count(r => r.Status == RncStatus.Resolvida),
            cancelada = rncs.Count(r => r.Status == RncStatus.Cancelada)
        };

        var prioritySummary = new
        {
            baixa = rncs.Count(r => r.Priority == 1),
            media = rncs.Count(r => r.Priority == 2),
            alta = rncs.Count(r => r.Priority == 3),
            critica = rncs.Count(r => r.Priority == 4)
        };

        var recentRncs = rncs
            .OrderByDescending(r => r.CreatedAt)
            .Take(10)
            .Select(r => new
            {
                r.Id,
                r.Number,
                r.Title,
                Status = (int)r.Status,
                StatusDisplay = r.Status.ToString(),
                r.Priority,
                PriorityDisplay = r.Priority == 1 ? "Baixa" : r.Priority == 2 ? "Média" : r.Priority == 3 ? "Alta" : "Crítica",
                r.CreatedAt,
                CreatedByUserName = r.CreatedByUser!.FullName
            })
            .ToList();

        return Ok(new
        {
            totalRncs = rncs.Count,
            statusSummary,
            prioritySummary,
            recentRncs
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRncDto dto)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var lastRnc = await _context.Rncs.OrderByDescending(r => r.Id).FirstOrDefaultAsync();
        var nextNumber = 1;

        if (lastRnc != null)
        {
            var match = Regex.Match(lastRnc.Number ?? string.Empty, "(\\d+)$");

            if (match.Success && int.TryParse(match.Value, out var parsedNumber))
            {
                nextNumber = parsedNumber + 1;
            }
            else
            {
                nextNumber = lastRnc.Id + 1;
            }
        }

        var rnc = new Rnc
        {
            Number = $"RNC-{nextNumber:D4}",
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            Priority = dto.Priority,
            Status = RncStatus.Aberta,
            CreatedByUserId = user.Id,
            AssignedToUserId = dto.AssignedToUserId,
            DueDate = dto.DueDate,
            CreatedAt = DateTime.UtcNow
        };

        _context.Rncs.Add(rnc);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = rnc.Id }, new { rnc.Id, rnc.Number });
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        var rnc = await _context.Rncs.FindAsync(id);
        if (rnc == null)
            return NotFound();

        rnc.Status = dto.Status;
        rnc.UpdatedAt = DateTime.UtcNow;

        if (dto.Status == RncStatus.Resolvida || dto.Status == RncStatus.Cancelada)
        {
            rnc.ClosedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public class CreateRncDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Priority { get; set; }
    public int? AssignedToUserId { get; set; }
    public DateTime? DueDate { get; set; }
}

public class UpdateStatusDto
{
    public RncStatus Status { get; set; }
}
