using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages.Tasks;

public class CreateModel(TodoDbContext db) : PageModel
{
    [BindProperty]
    public TaskInputModel Input { get; set; } = new();

    public void OnGet()
    {
        Input.Priority = TaskPriority.Normal;
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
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

        var task = new TaskItem
        {
            Title = Input.Title,
            Description = NormalizeDescription(Input.Description),
            DueDate = Input.DueDate,
            Priority = Input.Priority,
            IsCompleted = Input.IsCompleted,
            ModifiedAt = DateTime.UtcNow
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync(cancellationToken);

        TempData["StatusMessage"] = "Zadanie zostało dodane.";
        return RedirectToPage("/Index");
    }

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
