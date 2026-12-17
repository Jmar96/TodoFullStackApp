using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Services;

namespace TodoApi.Controllers;

[Authorize] // This ensures that all endpoints in this controller require authentication
[ApiController]
[Route("api/[controller]")] // Route becomes: api/todos
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    // GET: api/todos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoResponseDto>>> GetAll()
    {
        var todos = await _todoService.GetAllTodosAsync();
        return Ok(todos);
    }

    // GET: api/todos/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoResponseDto>> GetById(int id)
    {
        var todo = await _todoService.GetTodoByIdAsync(id);
        return Ok(todo);
    }

    // POST: api/todos
    [HttpPost]
    public async Task<ActionResult<TodoResponseDto>> Create([FromBody] CreateTodoDto createDto)
    {
        var createdTodo = await _todoService.CreateTodoAsync(createDto);
        return CreatedAtAction(nameof(GetById), new { id = createdTodo.Id }, createdTodo);
    }

    // PUT: api/todos/5
    [HttpPut("{id}")]
    public async Task<ActionResult<TodoResponseDto>> Update(int id, [FromBody] UpdateTodoDto updateDto)
    {
        var updatedTodo = await _todoService.UpdateTodoAsync(id, updateDto);
        return Ok(updatedTodo);
    }

    // DELETE: api/todos/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _todoService.DeleteTodoAsync(id);
        return NoContent(); // 204 No Content
    }
}
