using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

public enum TaskPriority
{
    Low = 1,
    Normal = 2,
    High = 3
}

public class TaskItem
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Normal;

    public bool IsCompleted { get; set; }

    public DateTime ModifiedAt { get; set; }
}
