using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // This tells EF Core to create a table named "Todos" based on the TodoItem class
    public DbSet<TodoItem> Todos { get; set; }
}
