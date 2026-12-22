  using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages;

public class QuickTasksModel(TodoDbContext db) : PageModel
{
    [BindProperty]
    public QuickTaskInput Input { get; set; } = new();

    public IReadOnlyList<TaskItem> Tasks { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken) => await LoadTasksAsync(cancellationToken);

    public async Task<IActionResult> OnPostAddAsync(CancellationToken cancellationToken)
    {
        Input.Title = Input.Title?.Trim() ?? string.Empty;
        if (!ModelState.IsValid)
        {
            await LoadTasksAsync(cancellationToken);
            return Page();
        }

        db.Tasks.Add(new TaskItem
        {
            Title = Input.Title,
            Priority = TaskPriority.Normal,
            ModifiedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);

        TempData["StatusMessage"] = "Zadanie zostało dodane.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        db.Tasks.Remove(task);
        await db.SaveChangesAsync(cancellationToken);

        TempData["StatusMessage"] = "Zadanie zostało usunięte.";
        return RedirectToPage();
    }

    private async Task LoadTasksAsync(CancellationToken cancellationToken)
    {
        Tasks = await db.Tasks.AsNoTracking()
            .OrderByDescending(task => task.ModifiedAt)
            .ThenByDescending(task => task.Id)
            .ToListAsync(cancellationToken);
    }
}

public class QuickTaskInput
{
    [Required(ErrorMessage = "Wpisz nazwę zadania.")]
    [StringLength(200, ErrorMessage = "Nazwa może mieć najwyżej 200 znaków.")]
    public string Title { get; set; } = string.Empty;
}
