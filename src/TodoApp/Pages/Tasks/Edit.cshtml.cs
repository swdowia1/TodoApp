using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages.Tasks;

public class EditModel(TodoDbContext db) : PageModel
{
    [BindProperty]
    public TaskInputModel Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        Input = new TaskInputModel
        {
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Priority = task.Priority,
            IsCompleted = task.IsCompleted
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        Input.Title = Input.Title?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(Input.Title))
        {
            ModelState.AddModelError("Input.Title", "Podaj tytuł zadania.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var task = await db.Tasks.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        task.Title = Input.Title;
        task.Description = string.IsNullOrWhiteSpace(Input.Description) ? null : Input.Description.Trim();
        task.DueDate = Input.DueDate;
        task.Priority = Input.Priority;
        task.IsCompleted = Input.IsCompleted;
        task.ModifiedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        TempData["StatusMessage"] = "Zmiany zostały zapisane.";
        return RedirectToPage("/Index");
    }
}
