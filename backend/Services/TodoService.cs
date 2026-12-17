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

    public async Task<IEnumerable<TodoResponseDto>> GetUserTodosAsync(string userId)
    {
        var todos = await _repository.GetAllByUserIdAsync(userId);
        return todos.Select(t => new TodoResponseDto(t.Id, t.Title, t.IsCompleted, t.CreatedAt));
    }

    public async Task<TodoResponseDto?> GetTodoByIdAsync(int id, string userId)
    {
        var todo = await _repository.GetByIdAndUserIdAsync(id, userId);
        if (todo == null) return null;

        return new TodoResponseDto(todo.Id, todo.Title, todo.IsCompleted, todo.CreatedAt);
    }

    public async Task<TodoResponseDto> CreateTodoAsync(CreateTodoDto dto, string userId)
    {
        var todo = new TodoItem
        {
            Title = dto.Title,
            IsCompleted = false,
            UserId = userId
        };

        var created = await _repository.CreateAsync(todo);
        return new TodoResponseDto(created.Id, created.Title, created.IsCompleted, created.CreatedAt);
    }

    public async Task<bool> UpdateTodoAsync(int id, UpdateTodoDto dto, string userId)
    {
        var existing = await _repository.GetByIdAndUserIdAsync(id, userId);
        if (existing == null) return false;

        existing.Title = dto.Title;
        existing.IsCompleted = dto.IsCompleted;

        await _repository.UpdateAsync(existing);
        return true;
    }

    public async Task<bool> DeleteTodoAsync(int id, string userId)
    {
        var existing = await _repository.GetByIdAndUserIdAsync(id, userId);
        if (existing == null) return false;

        await _repository.DeleteAsync(existing);
        return true;
    }
}
