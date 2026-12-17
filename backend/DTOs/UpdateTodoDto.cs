using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs;

public class UpdateTodoDto
{
    private string v1;
    private bool v2;

    public UpdateTodoDto(string v1, bool v2)
    {
        this.v1 = v1;
        this.v2 = v2;
    }

    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}
