using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApi.Controllers;
using TodoApi.DTOs;
using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests;

public class TodosControllerTests
{
    private readonly Mock<ITodoService> _mockService;
    private readonly TodosController _controller;
    private const string TestUserId = "test-user-id";

    public TodosControllerTests()
    {
        _mockService = new Mock<ITodoService>();
        _controller = new TodosController(_mockService.Object);

        // Simulate an authenticated JWT user in HttpContext
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, TestUserId),
            new(ClaimTypes.Email, "test@example.com")
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithUserTodos()
    {
        // 1. Arrange
        var fakeDtos = new List<TodoResponseDto>
        {
            new(1, "Task 1", false, DateTime.UtcNow),
            new(2, "Task 2", true, DateTime.UtcNow)
        };

        _mockService
            .Setup(s => s.GetUserTodosAsync(TestUserId))
            .ReturnsAsync(fakeDtos);

        // 2. Act
        var actionResult = await _controller.GetAll();

        // 3. Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedTodos = Assert.IsAssignableFrom<IEnumerable<TodoResponseDto>>(okResult.Value);
        Assert.Equal(2, returnedTodos.Count());
    }

    [Fact]
    public async Task GetById_WhenTodoNotFound_ReturnsNotFound()
    {
        // 1. Arrange
        _mockService
            .Setup(s => s.GetTodoByIdAsync(42, TestUserId))
            .ReturnsAsync((TodoResponseDto?)null);

        // 2. Act
        var actionResult = await _controller.GetById(42);

        // 3. Assert
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtActionWithCreatedTodo()
    {
        // 1. Arrange
        var createDto = new CreateTodoDto { Title = "New Todo" };
        var createdDto = new TodoResponseDto(7, "New Todo", false, DateTime.UtcNow);

        _mockService
            .Setup(s => s.CreateTodoAsync(createDto, TestUserId))
            .ReturnsAsync(createdDto);

        // 2. Act
        var actionResult = await _controller.Create(createDto);

        // 3. Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal(nameof(TodosController.GetById), createdResult.ActionName);
        Assert.Equal(7, createdResult.RouteValues?["id"]);
        Assert.Equal(createdDto, createdResult.Value);
    }

    [Fact]
    public async Task Update_WhenTodoDoesNotExist_ReturnsNotFound()
    {
        // 1. Arrange
        var updateDto = new UpdateTodoDto("Updated Title", true);
        _mockService
            .Setup(s => s.UpdateTodoAsync(99, updateDto, TestUserId))
            .ReturnsAsync(false);

        // 2. Act
        var result = await _controller.Update(99, updateDto);

        // 3. Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_WhenTodoExists_ReturnsNoContent()
    {
        // 1. Arrange
        _mockService
            .Setup(s => s.DeleteTodoAsync(5, TestUserId))
            .ReturnsAsync(true);

        // 2. Act
        var result = await _controller.Delete(5);

        // 3. Assert
        Assert.IsType<NoContentResult>(result);
    }
}
