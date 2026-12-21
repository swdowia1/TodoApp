using System.ComponentModel.DataAnnotations;
using TodoApp.Models;

namespace TodoApp.Pages.Tasks;

public class TaskInputModel
{
    [Required(ErrorMessage = "Podaj tytuł zadania.")]
    [StringLength(200, ErrorMessage = "Tytuł może mieć najwyżej 200 znaków.")]
    public string Title { get; set; } = string.Empty;

    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [EnumDataType(typeof(TaskPriority), ErrorMessage = "Wybierz prawidłowy priorytet.")]
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;

    public bool IsCompleted { get; set; }
}
