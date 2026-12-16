using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoResponseDto>> GetAllTodosAsync();
    Task<TodoResponseDto> GetTodoByIdAsync(int id);
    Task<TodoResponseDto> CreateTodoAsync(CreateTodoDto createDto);
    Task<TodoResponseDto> UpdateTodoAsync(int id, UpdateTodoDto updateDto);
    Task DeleteTodoAsync(int id);
}
