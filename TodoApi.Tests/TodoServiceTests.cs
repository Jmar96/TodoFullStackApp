using Moq;
using TodoApi.DTOs;
using TodoApi.Models;
using TodoApi.Repositories;
using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests;

public class TodoServiceTests
{
    private readonly Mock<ITodoRepository> _mockRepo;
    private readonly TodoService _service;

    public TodoServiceTests()
    {
        // Runs before EVERY test to give us a fresh mock repository
        _mockRepo = new Mock<ITodoRepository>();
        _service = new TodoService(_mockRepo.Object);
    }

    [Fact]
    public async Task GetUserTodosAsync_ReturnsOnlyTodosForGivenUser()
    {
        // 1. Arrange
        var userId = "user-123";
        var fakeTodos = new List<TodoItem>
        {
            new() { Id = 1, Title = "Learn xUnit", IsCompleted = false, UserId = userId },
            new() { Id = 2, Title = "Master Moq", IsCompleted = true, UserId = userId }
        };

        _mockRepo
            .Setup(repo => repo.GetAllByUserIdAsync(userId))
            .ReturnsAsync(fakeTodos);

        // 2. Act
        var result = (await _service.GetUserTodosAsync(userId)).ToList();

        // 3. Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Learn xUnit", result[0].Title);
        Assert.True(result[1].IsCompleted);
    }

    [Fact]
    public async Task GetTodoByIdAsync_WhenTodoDoesNotExist_ReturnsNull()
    {
        // 1. Arrange
        _mockRepo
            .Setup(repo => repo.GetByIdAndUserIdAsync(99, "user-123"))
            .ReturnsAsync((TodoItem?)null);

        // 2. Act
        var result = await _service.GetTodoByIdAsync(99, "user-123");

        // 3. Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateTodoAsync_AssignsUserIdAndReturnsDto()
    {
        // 1. Arrange
        var userId = "user-123";
        var createDto = new CreateTodoDto { Title = "Build Full-Stack App" };

        _mockRepo
            .Setup(repo => repo.CreateAsync(It.IsAny<TodoItem>()))
            .ReturnsAsync((TodoItem item) =>
            {
                item.Id = 10; // Simulate DB generating an ID
                return item;
            });

        // 2. Act
        var result = await _service.CreateTodoAsync(createDto, userId);

        // 3. Assert
        Assert.Equal(10, result.Id);
        Assert.Equal("Build Full-Stack App", result.Title);
        Assert.False(result.IsCompleted);

        // Verify the repository actually received the item with the right UserId
        _mockRepo.Verify(repo => repo.CreateAsync(
            It.Is<TodoItem>(t => t.UserId == userId && t.Title == "Build Full-Stack App")),
            Times.Once);
    }

    [Fact]
    public async Task DeleteTodoAsync_WhenTodoBelongsToUser_ReturnsTrue()
    {
        // 1. Arrange
        var userId = "user-123";
        var existingTodo = new TodoItem { Id = 5, Title = "Delete me", UserId = userId };

        _mockRepo
            .Setup(repo => repo.GetByIdAndUserIdAsync(5, userId))
            .ReturnsAsync(existingTodo);

        // 2. Act
        var result = await _service.DeleteTodoAsync(5, userId);

        // 3. Assert
        Assert.True(result);
        _mockRepo.Verify(repo => repo.DeleteAsync(existingTodo), Times.Once);
    }
}
