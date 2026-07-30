using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public sealed class TaskRepository(AppDbContext db) : ITaskRepository
{
    public async Task<IReadOnlyList<TaskItem>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        => await db.Tasks.AsNoTracking().Where(x => x.UserId == userId).OrderBy(x => x.DueDate).ToListAsync(ct);
    public Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default) => db.Tasks.FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task AddAsync(TaskItem task, CancellationToken ct = default) => db.Tasks.AddAsync(task, ct).AsTask();
    public void Remove(TaskItem task) => db.Tasks.Remove(task);
    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
