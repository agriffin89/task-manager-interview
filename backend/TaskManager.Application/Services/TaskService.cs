using TaskManager.Application.Common;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Models;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public sealed class TaskService(ITaskRepository repository)
{
    public async Task<IReadOnlyList<TaskResponse>> GetAllAsync(int userId, CancellationToken ct = default)
        => (await repository.GetByUserIdAsync(userId, ct)).Select(Map).ToList();

    public async Task<ServiceResult<TaskResponse>> GetByIdAsync(int id, int userId, CancellationToken ct = default)
    {
        var task = await repository.GetByIdAsync(id, ct);
        if (task is null || task.UserId != userId)
            return ServiceResult<TaskResponse>.Fail("Task not found.", ServiceErrorType.NotFound);
        return ServiceResult<TaskResponse>.Ok(Map(task));
    }

    public async Task<ServiceResult<TaskResponse>> CreateAsync(CreateTaskRequest request, int userId, CancellationToken ct = default)
    {
        var validation = Validate(request.Title);
        if (validation is not null) return ServiceResult<TaskResponse>.Fail(validation, ServiceErrorType.Validation);
        var task = new TaskItem { Title = request.Title.Trim(), Description = request.Description?.Trim(), Status = request.Status, DueDate = request.DueDate, UserId = userId };
        await repository.AddAsync(task, ct);
        await repository.SaveChangesAsync(ct);
        return ServiceResult<TaskResponse>.Ok(Map(task));
    }

    public async Task<ServiceResult<TaskResponse>> UpdateAsync(int id, UpdateTaskRequest request, int userId, CancellationToken ct = default)
    {
        var validation = Validate(request.Title);
        if (validation is not null) return ServiceResult<TaskResponse>.Fail(validation, ServiceErrorType.Validation);
        var task = await repository.GetByIdAsync(id, ct);
        if (task is null || task.UserId != userId) return ServiceResult<TaskResponse>.Fail("Task not found.", ServiceErrorType.NotFound);
        task.Title = request.Title.Trim(); task.Description = request.Description?.Trim(); task.Status = request.Status; task.DueDate = request.DueDate;
        await repository.SaveChangesAsync(ct);
        return ServiceResult<TaskResponse>.Ok(Map(task));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id, int userId, CancellationToken ct = default)
    {
        var task = await repository.GetByIdAsync(id, ct);
        if (task is null || task.UserId != userId) return ServiceResult<bool>.Fail("Task not found.", ServiceErrorType.NotFound);
        repository.Remove(task); await repository.SaveChangesAsync(ct);
        return ServiceResult<bool>.Ok(true);
    }

    private static string? Validate(string title)
        => string.IsNullOrWhiteSpace(title) ? "Title is required." : title.Trim().Length > 100 ? "Title cannot exceed 100 characters." : null;
    private static TaskResponse Map(TaskItem task) => new(task.Id, task.Title, task.Description, task.Status, task.DueDate);
}
