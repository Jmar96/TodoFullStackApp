using TodoApi.DTOs;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _repository;

    public TodoService(ITodoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TodoResponseDto>> GetAllTodosAsync()
    {
        var todos = await _repository.GetAllAsync();
        return todos.Select(MapToDto);
    }

    public async Task<TodoResponseDto> GetTodoByIdAsync(int id)
    {
        var todo = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Todo with ID {id} was not found.");

        return MapToDto(todo);
    }

    public async Task<TodoResponseDto> CreateTodoAsync(CreateTodoDto createDto)
    {
        var todo = new TodoItem
        {
            Title = createDto.Title.Trim(),
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(todo);
        return MapToDto(created);
    }

    public async Task<TodoResponseDto> UpdateTodoAsync(int id, UpdateTodoDto updateDto)
    {
        var existingTodo = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Todo with ID {id} was not found.");

        existingTodo.Title = updateDto.Title.Trim();
        existingTodo.IsCompleted = updateDto.IsCompleted;

        await _repository.UpdateAsync(existingTodo);
        return MapToDto(existingTodo);
    }

    public async Task DeleteTodoAsync(int id)
    {
        var existingTodo = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Todo with ID {id} was not found.");

        await _repository.DeleteAsync(existingTodo);
    }

    private static TodoResponseDto MapToDto(TodoItem todo)
    {
        return new TodoResponseDto
        {
            Id = todo.Id,
            Title = todo.Title,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt
        };
    }
}
