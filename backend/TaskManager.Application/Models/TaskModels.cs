using TaskManager.Domain.Entities;

namespace TaskManager.Application.Models;

public sealed record TaskResponse(int Id, string Title, string? Description, TaskItemStatus Status, DateOnly DueDate);
public sealed record CreateTaskRequest(string Title, string? Description, TaskItemStatus Status, DateOnly DueDate);
public sealed record UpdateTaskRequest(string Title, string? Description, TaskItemStatus Status, DateOnly DueDate);
