using TodoApi.Models;

namespace TodoApi.Repositories;

public interface ITodoRepository
{
    Task<IEnumerable<TodoItem>> GetAllByUserIdAsync(string userId);
    Task<TodoItem?> GetByIdAndUserIdAsync(int id, string userId);
    Task<TodoItem> CreateAsync(TodoItem todo);
    Task UpdateAsync(TodoItem todo);
    Task DeleteAsync(TodoItem todo);
}
