using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Services;

namespace TodoApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    // Helper method to grab the logged-in user's ID from their JWT
    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("User ID claim missing from token.");

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoResponseDto>>> GetAll()
    {
        var todos = await _todoService.GetUserTodosAsync(GetUserId());
        return Ok(todos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoResponseDto>> GetById(int id)
    {
        var todo = await _todoService.GetTodoByIdAsync(id, GetUserId());
        if (todo == null) return NotFound();

        return Ok(todo);
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponseDto>> Create(CreateTodoDto dto)
    {
        var created = await _todoService.CreateTodoAsync(dto, GetUserId());
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTodoDto dto)
    {
        var updated = await _todoService.UpdateTodoAsync(id, dto, GetUserId());
        if (!updated) return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _todoService.DeleteTodoAsync(id, GetUserId());
        if (!deleted) return NotFound();

        return NoContent();
    }
}
