using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoResponseDto>> GetUserTodosAsync(string userId);
    Task<TodoResponseDto?> GetTodoByIdAsync(int id, string userId);
    Task<TodoResponseDto> CreateTodoAsync(CreateTodoDto dto, string userId);
    Task<bool> UpdateTodoAsync(int id, UpdateTodoDto dto, string userId);
    Task<bool> DeleteTodoAsync(int id, string userId);
}
