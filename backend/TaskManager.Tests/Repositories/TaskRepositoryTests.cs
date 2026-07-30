using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Tests.Repositories;

public sealed class TaskRepositoryTests
{
    [Fact]
    public async Task GetByUserIdAsync_ReturnsOnlyRequestedUsersTasks()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:"); await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options); await db.Database.EnsureCreatedAsync();
        db.Users.AddRange(new User { Id = 1, Username = "one", PasswordHash = "x" }, new User { Id = 2, Username = "two", PasswordHash = "x" });
        db.Tasks.AddRange(new TaskItem { Title = "Mine", UserId = 1 }, new TaskItem { Title = "Other", UserId = 2 }); await db.SaveChangesAsync();
        var result = await new TaskRepository(db).GetByUserIdAsync(1);
        Assert.Single(result); Assert.Equal("Mine", result[0].Title);
    }
}
