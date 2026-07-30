namespace TaskManager.Domain.Entities;

public sealed class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
    public DateOnly DueDate { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
}
