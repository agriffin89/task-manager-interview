using Moq;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Models;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;

namespace TaskManager.Tests.Services;

public sealed class TaskServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenTitleIsMissing_ReturnsValidationError()
    {
        var repository = new Mock<ITaskRepository>();
        var service = new TaskService(repository.Object);
        var result = await service.CreateAsync(new CreateTaskRequest("", null, TaskItemStatus.Pending, DateOnly.FromDateTime(DateTime.Today)), 1);
        Assert.False(result.Success); Assert.Equal("Title is required.", result.Error);
        repository.Verify(x => x.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTaskBelongsToAnotherUser_ReturnsNotFound()
    {
        var repository = new Mock<ITaskRepository>();
        repository.Setup(x => x.GetByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(new TaskItem { Id = 10, UserId = 2, Title = "Private" });
        var result = await new TaskService(repository.Object).GetByIdAsync(10, 1);
        Assert.False(result.Success); Assert.Equal("Task not found.", result.Error);
    }
}
