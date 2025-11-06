using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RNC.API.Data;
using RNC.API.Models;
using RNC.API.ViewModels;

namespace RNC.API.Controllers
{
    [Authorize]
    public class RncsController : Controller
    {
        private readonly RncDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RncsController(RncDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            const int pageSize = 10;

            page = Math.Max(page, 1);

            var baseQuery = _context.Rncs
                .Include(r => r.CreatedByUser)
                .Include(r => r.AssignedToUser)
                .OrderByDescending(r => r.CreatedAt)
                .AsQueryable();

            var totalItems = await baseQuery.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            if (page > totalPages)
            {
                page = totalPages;
            }

            var rncs = await baseQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var priorityCounts = await _context.Rncs
                .GroupBy(r => r.Priority)
                .Select(g => new { Priority = g.Key, Count = g.Count() })
                .ToListAsync();

            var statusCounts = await _context.Rncs
                .GroupBy(r => r.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            var countsDictionary = priorityCounts.ToDictionary(p => p.Priority, p => p.Count);
            var statusDictionary = statusCounts.ToDictionary(s => s.Status, s => s.Count);

            var prioritySummary = new List<PrioritySummaryViewModel>
            {
                new() { Priority = 1, Label = GetPriorityDisplay(1), Count = countsDictionary.GetValueOrDefault(1) },
                new() { Priority = 2, Label = GetPriorityDisplay(2), Count = countsDictionary.GetValueOrDefault(2) },
                new() { Priority = 3, Label = GetPriorityDisplay(3), Count = countsDictionary.GetValueOrDefault(3) },
                new() { Priority = 4, Label = GetPriorityDisplay(4), Count = countsDictionary.GetValueOrDefault(4) }
            };

            var viewModel = new RncDashboardViewModel
            {
                Items = rncs.Select(MapToListItem).ToList(),
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalItems = totalItems,
                    TotalPages = totalPages
                },
                PrioritySummary = prioritySummary,
                StatusSummary = Enum.GetValues<RncStatus>()
                    .Select(status => new StatusSummaryViewModel
                    {
                        Status = status,
                        Label = GetStatusDisplay(status),
                        Count = statusDictionary.GetValueOrDefault(status)
                    })
                    .ToList()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var rnc = await _context.Rncs
                .Include(r => r.CreatedByUser)
                .Include(r => r.AssignedToUser)
                .Include(r => r.Comments).ThenInclude(c => c.User)
                .Include(r => r.Attachments)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rnc == null)
            {
                return NotFound();
            }

            var detail = MapToDetail(rnc);
            var statusOptions = BuildStatusSelectList(rnc.Status);

            var pageModel = new RncDetailPageViewModel
            {
                Rnc = detail,
                Comment = new AddCommentViewModel { RncId = id },
                StatusUpdate = new UpdateStatusViewModel { RncId = id, Status = rnc.Status },
                StatusOptions = statusOptions
            };

            return View(pageModel);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new CreateRncViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateRncViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Challenge();
            }

            var rnc = new Rnc
            {
                Number = $"RNC-{DateTime.UtcNow:yyyyMMddHHmmss}",
                Title = model.Title,
                Description = model.Description,
                Category = model.Category,
                Priority = model.Priority,
                Status = RncStatus.Aberta,
                CreatedByUserId = currentUser.Id,
                CreatedAt = DateTime.UtcNow,
                DueDate = model.DueDate
            };

            _context.Rncs.Add(rnc);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "RNC criada com sucesso.";
            return RedirectToAction(nameof(Details), new { id = rnc.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> AddComment(AddCommentViewModel model)
        {
            var rnc = await _context.Rncs
                .Include(r => r.CreatedByUser)
                .Include(r => r.AssignedToUser)
                .Include(r => r.Comments).ThenInclude(c => c.User)
                .FirstOrDefaultAsync(r => r.Id == model.RncId);

            if (rnc == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                var invalidPageModel = new RncDetailPageViewModel
                {
                    Rnc = MapToDetail(rnc),
                    Comment = model,
                    StatusUpdate = new UpdateStatusViewModel { RncId = model.RncId, Status = rnc.Status },
                    StatusOptions = BuildStatusSelectList(rnc.Status)
                };

                return View("Details", invalidPageModel);
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Challenge();
            }

            var comment = new RncComment
            {
                RncId = model.RncId,
                Content = model.Content,
                CreatedAt = DateTime.UtcNow,
                UserId = currentUser.Id
            };

            _context.RncComments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = model.RncId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(UpdateStatusViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Details), new { id = model.RncId });
            }

            var rnc = await _context.Rncs.FirstOrDefaultAsync(r => r.Id == model.RncId);
            if (rnc == null)
            {
                return NotFound();
            }

            if (rnc.Status != model.Status)
            {
                rnc.Status = model.Status;
                rnc.UpdatedAt = DateTime.UtcNow;

                if (model.Status == RncStatus.Resolvida)
                {
                    rnc.ClosedAt ??= DateTime.UtcNow;
                }
                else if (model.Status == RncStatus.Aberta || model.Status == RncStatus.EmAndamento)
                {
                    rnc.ClosedAt = null;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Status atualizado com sucesso.";
            }

            return RedirectToAction(nameof(Details), new { id = model.RncId });
        }

        private static RncListItemViewModel MapToListItem(Rnc rnc)
        {
            return new RncListItemViewModel
            {
                Id = rnc.Id,
                Number = rnc.Number,
                Title = rnc.Title,
                Category = rnc.Category,
                Status = GetStatusDisplay(rnc.Status),
                Priority = GetPriorityDisplay(rnc.Priority),
                CreatedBy = FormatUser(rnc.CreatedByUser) ?? "—",
                AssignedTo = FormatUser(rnc.AssignedToUser),
                CreatedAt = rnc.CreatedAt
            };
        }

        private static RncDetailViewModel MapToDetail(Rnc rnc)
        {
            return new RncDetailViewModel
            {
                Id = rnc.Id,
                Number = rnc.Number,
                Title = rnc.Title,
                Description = rnc.Description,
                Category = rnc.Category,
                Status = GetStatusDisplay(rnc.Status),
                StatusValue = rnc.Status,
                Priority = GetPriorityDisplay(rnc.Priority),
                CreatedBy = FormatUser(rnc.CreatedByUser) ?? "—",
                AssignedTo = FormatUser(rnc.AssignedToUser),
                CreatedAt = rnc.CreatedAt,
                UpdatedAt = rnc.UpdatedAt,
                DueDate = rnc.DueDate,
                ClosedAt = rnc.ClosedAt,
                Resolution = rnc.Resolution,
                RootCause = rnc.RootCause,
                Comments = rnc.Comments
                    .OrderByDescending(c => c.CreatedAt)
                    .Select(c => new RncCommentViewModel
                    {
                        Id = c.Id,
                        Content = c.Content,
                        CreatedAt = c.CreatedAt,
                        Author = FormatUser(c.User) ?? "Usuário" 
                    })
                    .ToList()
            };
        }

        private static string GetStatusDisplay(RncStatus status) => status switch
        {
            RncStatus.Aberta => "Aberta",
            RncStatus.EmAndamento => "Em andamento",
            RncStatus.Resolvida => "Resolvida",
            RncStatus.Cancelada => "Cancelada",
            _ => status.ToString()
        };

        private static IEnumerable<SelectListItem> BuildStatusSelectList(RncStatus current)
        {
            return Enum.GetValues<RncStatus>()
                .Select(status => new SelectListItem
                {
                    Value = status.ToString(),
                    Text = GetStatusDisplay(status),
                    Selected = status == current
                })
                .ToList();
        }

        private static string GetPriorityDisplay(int priority) => priority switch
        {
            1 => "Baixa",
            2 => "Média",
            3 => "Alta",
            4 => "Crítica",
            _ => priority.ToString()
        };

        private static string? FormatUser(ApplicationUser? user)
        {
            if (user == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(user.FullName))
            {
                return string.IsNullOrWhiteSpace(user.UserName)
                    ? user.FullName
                    : $"{user.FullName} ({user.UserName})";
            }

            return user.UserName;
        }
    }
}
